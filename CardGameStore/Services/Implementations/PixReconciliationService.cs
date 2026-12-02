// =============================================================================
// PixReconciliationService.cs — Baixa centralizada de cobranças Pix pagas.
// Sem webhook do Inter, quem confirma o pagamento é esta reconciliação — antes
// a lógica vivia duplicada nos controllers (só rodava com alguém de tela aberta).
// Hoje controllers e robô passam pelo MESMO caminho pra não divergir.
//
// Idempotência em duas camadas:
//   1. Claim atômico no banco (UPDATE ... WHERE pago_em IS NULL): reconciliações
//      concorrentes (robô × botão "verificar" × GET de status) — só UMA ganha o
//      direito de aplicar os efeitos; as demais retornam o estado já baixado.
//   2. Índice único ix_ext_tx_source_external_id em external_transactions:
//      última linha de defesa contra lançamento financeiro duplicado por txid.
// =============================================================================

using System.Text.Json;
using CardGameStore.Data;
using CardGameStore.DTOs;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using CardGameStore.Services.Pedidos;

namespace CardGameStore.Services.Implementations;

public class PixReconciliationService : IPixReconciliationService
{
    private readonly AppDbContext     _db;
    private readonly InterSyncService _inter;
    private readonly IComandaService  _comanda;
    private readonly IEmailService    _email;
    private readonly IPushService     _push;
    private readonly ILogger<PixReconciliationService> _logger;
    private readonly PedidoVendaService? _pedidoVenda;
    private readonly PdvPixVendaService? _pdvPixVenda;

    public PixReconciliationService(
        AppDbContext db, InterSyncService inter, IComandaService comanda,
        IEmailService email, IPushService push, ILogger<PixReconciliationService> logger,
        PedidoVendaService? pedidoVenda = null, PdvPixVendaService? pdvPixVenda = null)
    {
        _pedidoVenda = pedidoVenda;
        _pdvPixVenda = pdvPixVenda;
        _db      = db;
        _inter   = inter;
        _comanda = comanda;
        _email   = email;
        _push    = push;
        _logger  = logger;
    }

    /// <summary>Push que só pode sair depois do commit — dentro da transação, um
    /// envio lento seguraria o lock, e um rollback avisaria de um pagamento que
    /// não foi confirmado.</summary>
    private sealed record AvisoPendente(Guid UserId, string Titulo, string Corpo, string Link);

    /// <summary>Push pra equipe da loja que também só sai depois do commit (pedido do site pago).</summary>
    private sealed record AvisoDaEquipe(List<Guid> Ids, string Titulo, string Corpo);

    public async Task<PixReconciliationResult> ReconciliarAsync(PixCobranca pix, Guid? adminId = null)
    {
        // PagoEm preenchido = esta cobrança já foi baixada (tela ou robô) — não repete.
        if (pix.PagoEm is not null)
            return new PixReconciliationResult { Status = pix.Status, PagoEm = pix.PagoEm };

        var cfg = await _db.IntegrationConfigs.FirstOrDefaultAsync(c => c.Source == "inter");
        if (cfg is null)
            return new PixReconciliationResult { Status = pix.Status, Error = "Integração com o Inter não configurada." };

        // Consulta HTTP ao Inter fica FORA da transação (lenta, sem necessidade de lock).
        var consulta = await _inter.ConsultarCobrancaAsync(cfg, pix.TxId);
        if (consulta.Error is not null)
            return new PixReconciliationResult { Status = pix.Status, Error = consulta.Error };

        pix.Status = consulta.Status ?? pix.Status;
        if (pix.Status != "CONCLUIDA")
        {
            await _db.SaveChangesAsync();
            return new PixReconciliationResult { Status = pix.Status };
        }

        ComandaDto? comandaFechada = null;
        AvisoPendente? aviso = null;
        AvisoDaEquipe? avisoEquipe = null;
        AvisoDoCliente? avisoCliente = null;
        Guid? comprovanteDaInscricao = null;
        var baixaEfetuada = false;

        // Transação manual precisa rodar dentro da execution strategy
        // (EnableRetryOnFailure do Npgsql rejeita transação solta).
        var strategy = _db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            // ── CLAIM ATÔMICO ────────────────────────────────────────────────
            // Só um executor (robô, botão "verificar" ou GET de status) consegue
            // gravar PagoEm; quem perde a corrida aborta aqui e devolve o estado
            // já baixado — sem duplicar fechamento de comanda, pagamento de
            // crediário, inscrição ou lançamento financeiro.
            var agora = DateTime.UtcNow;
            var claimed = await _db.PixCobrancas
                .Where(p => p.Id == pix.Id && p.PagoEm == null)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.PagoEm, agora));

            if (claimed == 0)
            {
                await tx.RollbackAsync();
                return;
            }

            baixaEfetuada = true;
            pix.PagoEm = agora; // espelha no objeto rastreado (ExecuteUpdate não toca o tracker)
            // Quem assina a baixa: o admin que disparou pela tela ou, no robô, quem gerou a cobrança.
            var adminEfetivo = adminId ?? pix.CriadoPorAdminId;

            switch (pix.Origem)
            {
                case PixCobrancaOrigem.Comanda:
                    comandaFechada = await BaixarComandaAsync(pix, adminEfetivo);
                    break;
                case PixCobrancaOrigem.Crediario:
                    await BaixarCrediarioAsync(pix, adminEfetivo);
                    break;
                case PixCobrancaOrigem.Campeonato:
                    aviso = await BaixarCampeonatoAsync(pix);
                    if (aviso is not null) comprovanteDaInscricao = pix.ChampionshipParticipantId;
                    break;
                case PixCobrancaOrigem.Reserva:
                    (avisoEquipe, avisoCliente) = await BaixarReservaAsync(pix);
                    break;
                // Pix do PDV (chave "pdv-pix-qr"): a venda é gravada depois do commit (mora no Mongo).
                case PixCobrancaOrigem.VendaAvulsa:
                    break;
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        });

        if (!baixaEfetuada)
        {
            // Outro fluxo ganhou o claim — relê pra devolver o estado real gravado por ele.
            await _db.Entry(pix).ReloadAsync();
            return new PixReconciliationResult { Status = pix.Status, PagoEm = pix.PagoEm };
        }

        // Pedido do site pago = venda do dia. Fora da transação: a venda mora no Mongo. Falha aqui não desfaz a baixa — o serviço avisa
        // os admins e o "Homologar" continua resolvendo.
        // Pix do PDV pago = a venda montada no caixa entra agora, mesmo com a tela do PDV fechada (robô).
        // Falha aqui não desfaz a baixa: a tela mostra o motivo e o Vigia avisa (pix-pdv-sem-venda).
        if (pix.Origem == PixCobrancaOrigem.VendaAvulsa && _pdvPixVenda is not null)
        {
            try { await _pdvPixVenda.RegistrarVendaDoPagamentoAsync(pix); }
            catch (Exception ex) { _logger.LogError(ex, "Venda do PDV não registrada após o Pix {TxId}.", pix.TxId); }
        }

        if (pix.Origem == PixCobrancaOrigem.Reserva && _pedidoVenda is not null)
        {
            try { await _pedidoVenda.RegistrarVendaDoPagamentoAsync(pix); }
            catch (Exception ex) { _logger.LogError(ex, "Venda do pedido não registrada após o Pix {TxId}.", pix.TxId); }
        }

        if (avisoEquipe is not null)
        {
            try { await _push.SendToManyAsync(avisoEquipe.Ids, avisoEquipe.Titulo, avisoEquipe.Corpo, "/admin/reservas"); }
            catch (Exception ex) { _logger.LogWarning(ex, "Push do pedido pago não saiu pra loja (tx {TxId}).", pix.TxId); }
        }

        if (avisoCliente is not null)
        {
            // Chave "avisos-pedido-cliente": o sininho já está gravado; falha de push não desfaz o pagamento.
            try { await _push.SendAsync(avisoCliente.UserId, avisoCliente.Titulo, avisoCliente.Corpo, AvisoDoCliente.Link, avisoCliente.Imagem); }
            catch (Exception ex) { _logger.LogWarning(ex, "Push do pedido pago não saiu pro cliente (tx {TxId}).", pix.TxId); }
        }

        // Chave "comprovante-inscricao": a vaga ficou garantida — comprovante por e-mail (melhor-esforço, depois do commit)
        if (comprovanteDaInscricao is Guid participanteId)
        {
            await Campeonatos.EmailDaInscricao.EnviarComprovanteAsync(_db, _email, _logger, participanteId);
            // Chave "aviso-inscricao-loja": a equipe fica sabendo que a vaga foi paga
            await Campeonatos.AvisoDaInscricaoPraLoja.AvisarAsync(_db, _push, _logger, participanteId, pix.ValorEmCentavos);
        }

        if (aviso is not null)
        {
            // Falha de push não desfaz pagamento: o aviso no sininho já está gravado.
            try { await _push.SendAsync(aviso.UserId, aviso.Titulo, aviso.Corpo, aviso.Link); }
            catch (Exception ex) { _logger.LogWarning(ex, "Push da inscrição paga não saiu (tx {TxId}).", pix.TxId); }
        }

        _logger.LogInformation("Cobrança Pix {TxId} ({Origem}) paga — baixa efetuada.", pix.TxId, pix.Origem);
        return new PixReconciliationResult
        {
            Status          = pix.Status,
            PagoEm          = pix.PagoEm,
            BaixaEfetuada   = true,
            ComandaFechada  = comandaFechada,
        };
    }

    // ── Comanda: paga → fecha como "Pix" ──────────────────────────────────────
    private async Task<ComandaDto?> BaixarComandaAsync(PixCobranca pix, Guid fechadoPor)
    {
        if (pix.ComandaId is null) return null;

        // Guarda extra (o claim do PagoEm já impede execução concorrente): se a
        // comanda foi fechada por outro caminho (dinheiro no balcão) enquanto a
        // cobrança estava ativa, não reabre nem duplica pontos/notificações.
        var info = await _db.Comandas
            .Where(c => c.Id == pix.ComandaId)
            .Select(c => new { Status = (ComandaStatus?)c.Status, c.TotalInCents, c.PointsApplied, NomeCliente = (string?)c.User!.Name })
            .FirstOrDefaultAsync();

        if (info?.Status is null or ComandaStatus.Fechada or ComandaStatus.Cancelada or ComandaStatus.Estornada) return null;

        // Desconto autorizado no fechamento, gravado quando o QR foi gerado.
        var desconto = pix.DescontoEmCentavos ?? 0;

        // A comanda mudou depois do QR (item a mais, pontos tirados...): o Pix pago não cobre
        // o que está em aberto. Não fecha — senão o item novo sairia de graça ou a diferença
        // viraria um desconto que ninguém deu. A comanda fica aberta e o admin acerta o resto.
        var emAberto = Math.Max(0, info.TotalInCents - info.PointsApplied);
        if (emAberto != pix.ValorEmCentavos + desconto)
        {
            _logger.LogWarning("Pix {TxId} da comanda {ComandaId} pago, mas a comanda mudou depois do QR — fica aberta.",
                pix.TxId, pix.ComandaId);
            await AvisarAdminsPixDeComandaAlterada(pix, info.NomeCliente, emAberto - desconto - pix.ValorEmCentavos);
            return null;
        }

        try
        {
            return await _comanda.CloseComandaAsync(pix.ComandaId.Value, fechadoPor, "Pix", discountInCents: desconto);
        }
        catch (InvalidOperationException)
        {
            // Comanda fechada por outro caminho enquanto a cobrança estava ativa — ignora.
            return null;
        }
    }

    // ── Crediário: paga → registra PagamentoCrediario e quita se zerou ────────
    // O dinheiro já caiu no Inter, então o valor é registrado INTEIRO mesmo quando a
    // conta foi acertada por outro meio depois de o QR ser gerado (ou já estava
    // quitada). Pix de várias contas ("pagar tudo") é distribuído na ordem gravada
    // na cobrança — vencimento mais antigo primeiro. O que passar dos saldos vira
    // crédito (cashback) do cliente.
    private async Task BaixarCrediarioAsync(PixCobranca pix, Guid adminId)
    {
        var alvos = new List<Guid>();
        if (!string.IsNullOrWhiteSpace(pix.CrediarioIdsJson))
        {
            try { alvos = JsonSerializer.Deserialize<List<Guid>>(pix.CrediarioIdsJson) ?? new List<Guid>(); }
            catch (JsonException) { alvos = new List<Guid>(); }
        }
        if (alvos.Count == 0 && pix.CrediarioId is Guid unico) alvos.Add(unico);

        var varias   = alvos.Count > 1;
        var origem   = varias ? $"Pix único de {alvos.Count} contas (txid {pix.TxId})" : $"Cobrança Pix automática (txid {pix.TxId})";
        var restante = pix.ValorEmCentavos;

        var                 pagas           = new List<Crediario>();
        Crediario?          primeira        = null;
        Crediario?          ultimaPaga      = null;
        PagamentoCrediario? ultimoPagamento = null;

        foreach (var id in alvos)
        {
            var conta = await _db.Crediarios.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
            if (conta is null) continue;
            primeira ??= conta;
            if (restante <= 0 || conta.Status == CrediariosStatus.Pago) continue;

            var parte = Math.Min(restante, conta.SaldoRestanteEmCentavos);
            if (parte <= 0) continue;

            // Soma no banco (não na memória) pra não perder pagamento lançado no caixa ao mesmo tempo
            await _db.Crediarios
                .Where(c => c.Id == conta.Id)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.ValorPagoEmCentavos, c => c.ValorPagoEmCentavos + parte));
            await _db.Entry(conta).ReloadAsync();

            ultimoPagamento = new PagamentoCrediario
            {
                CrediarioId     = conta.Id,
                ValorEmCentavos = parte,
                FormaPagamento  = "Pix",
                Observacao      = origem,
                AdminId         = adminId,
            };
            _db.PagamentosCrediario.Add(ultimoPagamento);
            ultimaPaga = conta;
            restante  -= parte;
            pagas.Add(conta);
        }

        // Sobrou dinheiro (conta acertada por outro meio, ou paga a mais): entra inteiro
        // na última conta paga (ou na primeira, se nenhuma tinha saldo) e vira crédito.
        if (restante > 0)
        {
            var destino = ultimaPaga ?? primeira;
            if (destino is null)
            {
                _logger.LogError(
                    "Cobrança Pix {TxId} paga (R$ {Valor:N2}), mas nenhuma das contas de crediário existe mais — confira no extrato do Inter e lance à mão.",
                    pix.TxId, pix.ValorEmReais);
                return;
            }

            var excedente = restante;
            await _db.Crediarios
                .Where(c => c.Id == destino.Id)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.ValorPagoEmCentavos, c => c.ValorPagoEmCentavos + excedente));
            await _db.Entry(destino).ReloadAsync();

            var obs = $"{origem} — {Common.Dinheiro.Brl(excedente / 100m)} acima do saldo virou crédito do cliente";
            if (ultimoPagamento is not null && ultimoPagamento.CrediarioId == destino.Id)
            {
                ultimoPagamento.ValorEmCentavos += excedente;
                ultimoPagamento.Observacao       = obs;
            }
            else
            {
                _db.PagamentosCrediario.Add(new PagamentoCrediario
                {
                    CrediarioId     = destino.Id,
                    ValorEmCentavos = excedente,
                    FormaPagamento  = "Pix",
                    Observacao      = obs,
                    AdminId         = adminId,
                });
            }

            if (destino.User is not null)
            {
                destino.User.BalanceInCents += excedente;
                destino.User.UpdatedAt       = DateTime.UtcNow;
            }
            _logger.LogWarning(
                "Cobrança Pix {TxId} pagou R$ {Excedente:N2} além do saldo do crediário — valor creditado no saldo do cliente {UserId}.",
                pix.TxId, excedente / 100m, destino.UserId);
        }

        // Quitação só no fim: o Reload do excedente acima desfaria uma quitação feita antes
        foreach (var conta in pagas) QuitarSeZerou(conta, adminId);

        _logger.LogInformation(
            "Cobrança Pix {TxId} confirmada — R$ {Valor:N2} registrados em {Qtd} conta(s) de crediário",
            pix.TxId, pix.ValorEmReais, alvos.Count);
    }

    private void QuitarSeZerou(Crediario conta, Guid adminId)
    {
        // Tolerância de 1 centavo para arredondamentos
        if (conta.Status == CrediariosStatus.Pago || conta.SaldoRestanteEmCentavos > 1) return;

        conta.Status         = CrediariosStatus.Pago;
        conta.DataPagamento  = DateTime.UtcNow;
        conta.PagoPorAdminId = adminId;

        if (!string.IsNullOrWhiteSpace(conta.User?.Email))
            _ = _email.SendCrediarioPagoAsync(conta.User.Email, conta.User.Name, conta.ValorEmReais);
    }

    // ── Campeonato: paga → marca a inscrição como paga (Pix) ──────────────────
    // Devolve o aviso a enviar depois do commit: quem pagou e fechou a tela não
    // ficava sabendo que a vaga foi confirmada — a baixa acontecia calada aqui.
    private async Task<AvisoPendente?> BaixarCampeonatoAsync(PixCobranca pix)
    {
        var participant = await _db.ChampionshipParticipants
            .Include(p => p.Championship)
            .FirstOrDefaultAsync(p => p.Id == pix.ChampionshipParticipantId);

        if (participant is null || participant.EntryFeePaidAt is not null) return null;

        participant.EntryFeePaidAt        = DateTime.UtcNow;
        participant.EntryFeePaymentMethod = "Pix";
        participant.InscricaoExpiraEm     = null; // pagou: a vaga deixa de ter prazo
        _logger.LogInformation("Inscrição {ParticipantId} paga via Pix (tx {TxId}).", participant.Id, pix.TxId);

        var campeonato = participant.Championship?.Name ?? "campeonato";
        var titulo = $"Inscrição confirmada — {campeonato}";
        var corpo  = $"Pagamento recebido. Sua vaga está garantida e você é o jogador #{participant.PlayerNumber}.";

        _db.Notifications.Add(new Notification
        {
            UserId    = participant.UserId,
            Title     = titulo,
            Body      = corpo,
            Link      = "/cliente",
            CreatedAt = DateTime.UtcNow,
        });

        return new AvisoPendente(participant.UserId, titulo, corpo, "/cliente");
    }

    // ── Reserva: paga → quita SÓ os itens do snapshot da cobrança ─────────────
    // A cobrança guarda (ReservationItemIdsJson) os IDs das pré-vendas somadas no
    // valor no momento da geração. Isso evita dois desvios:
    //   • item que ENTROU no grupo depois (fila legada convertida em pré-venda)
    //     não sai "pago de graça" — segue aguardando pagamento;
    //   • item CANCELADO depois da geração não é baixado — é contado e sinalizado
    //     no lançamento financeiro (o valor cobrado incluía esse item).
    // Cobranças antigas (sem snapshot, null) caem no comportamento legado: quitar
    // o grupo inteiro — é o que a tela/robô já faziam antes desta vinculação.
    private async Task<(AvisoDaEquipe? Equipe, AvisoDoCliente? Cliente)> BaixarReservaAsync(PixCobranca pix)
    {
        if (pix.ReservationGroupId is null) return (null, null);
        var groupId = pix.ReservationGroupId.Value;

        HashSet<Guid>? snapshot = null;
        if (!string.IsNullOrWhiteSpace(pix.ReservationItemIdsJson))
        {
            try
            {
                snapshot = JsonSerializer.Deserialize<List<Guid>>(pix.ReservationItemIdsJson!)?.ToHashSet();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Snapshot de itens inválido na cobrança {TxId} — caindo no modo legado (grupo inteiro).", pix.TxId);
            }
        }

        // Quita as pré-vendas ativas do grupo que estão no snapshot (ou todas, no legado):
        // ExpiresAt vira null (deixa de marcar "ainda não paga") e PaymentMethod vira "pix".
        var itens = await _db.ProductReservations
            .Where(r => r.ReservationGroupId == groupId && r.Kind == "pre_venda" && r.Status == "active")
            .ToListAsync();
        var quitados = 0;
        var pagos = new List<Guid>();
        foreach (var r in itens)
        {
            if (snapshot is not null && !snapshot.Contains(r.Id)) continue;
            r.ExpiresAt     = null;
            r.PaymentMethod = "pix";
            quitados++;
            pagos.Add(r.Id);
        }

        // Itens do snapshot cancelados entre a geração e o pagamento: o cliente pagou
        // por eles mesmo assim — fica sinalizado no lançamento financeiro e no log.
        var canceladosCobrados = 0;
        var reativados = 0;
        if (snapshot is { Count: > 0 })
        {
            var cancelados = await _db.ProductReservations
                .Include(r => r.User)
                .Where(r => snapshot.Contains(r.Id) && r.Status == "cancelled" && r.Kind == "pre_venda")
                .ToListAsync();

            // Quem pagou quer o produto. Se o estoque ainda der, o pedido volta como pago
            // (aguardando retirada); senão os admins são avisados.
            if (cancelados.Count > 0)
            {
                foreach (var r in cancelados)
                {
                    if (!await TirarDoEstoqueAsync(r)) continue;
                    r.Status        = "active";
                    r.CancelledAt   = null;
                    r.ExpiresAt     = null;
                    r.PaymentMethod = "pix";
                    reativados++;
                    pagos.Add(r.Id);
                }
                await AvisarAdminsPixDePedidoCanceladoAsync(pix, cancelados[0].User?.Name, reativados, cancelados.Count - reativados);
            }

            canceladosCobrados = cancelados.Count - reativados;
            if (canceladosCobrados > 0)
                _logger.LogWarning(
                    "Cobrança Pix {TxId} paga com {N} item(ns) cancelado(s) após a geração (grupo {GroupId}) — valor cobrado inclui itens cancelados; tratar estorno manualmente.",
                    pix.TxId, canceladosCobrados, groupId);
            if (reativados > 0)
                _logger.LogWarning(
                    "Cobrança Pix {TxId} paga depois do cancelamento: {N} item(ns) reativado(s) como pago(s) (grupo {GroupId}).",
                    pix.TxId, reativados, groupId);
        }

        // Lançamento financeiro deduplicado pelo txid (AnyAsync + índice único
        // ix_ext_tx_source_external_id como segunda barreira).
        var jaLancado = await _db.ExternalTransactions
            .AnyAsync(x => x.Source == "inter" && x.ExternalId == pix.TxId);
        if (!jaLancado)
        {
            var notas = $"Pagamento via Pix da pré-venda {groupId}";
            if (reativados > 0)
                notas += $" — pago depois de cancelado: {reativados} item(ns) reativado(s) como pago(s).";
            if (canceladosCobrados > 0)
                notas += $" — ATENÇÃO: {canceladosCobrados} item(ns) cancelado(s) após a geração foram cobrados mesmo assim (verificar estorno).";

            _db.ExternalTransactions.Add(new ExternalTransaction
            {
                Source      = "inter",
                ExternalId  = pix.TxId,
                Type        = "income",
                Amount      = pix.ValorEmCentavos / 100m,
                Description = $"Pix Pré-venda Grupo {groupId.ToString().Substring(0, 8)}",
                DueDate     = pix.ExpiraEm,
                PaidAt      = pix.PagoEm,
                Status      = "paid",
                Notes       = notas,
            });
        }

        // A loja segue avisada só pelos itens quitados (o reativado já tem aviso próprio pros admins); o cliente é
        // avisado sempre que algo dele ficou pago — inclusive o pedido que estava cancelado e voltou (Codex no PR #192).
        var equipe = quitados > 0 ? await AvisarEquipePedidoPagoAsync(pix, groupId) : null;
        return (equipe, await AvisarClientePedidoPagoAsync(pix, pagos));
    }

    /// <summary>
    /// Chave "avisos-pedido-cliente": o cliente fica sabendo que o Pix caiu mesmo de tela fechada
    /// (antes só via com a tela do Pix aberta). Gravado na transação da baixa; o push sai depois do commit.
    /// </summary>
    private async Task<AvisoDoCliente?> AvisarClientePedidoPagoAsync(PixCobranca pix, List<Guid> pagos)
    {
        if (pagos.Count == 0 || !await AvisoAoCliente.LigadoAsync(_db)) return null;
        var itens = await _db.ProductReservations.AsNoTracking()
            .Include(r => r.Product).Include(r => r.Variant)
            .Where(r => pagos.Contains(r.Id))
            .ToListAsync();
        if (itens.Count == 0) return null;

        var (titulo, corpo) = AvisoAoCliente.PixConfirmado(AvisoAoCliente.OQue(itens), pix.ValorEmCentavos);
        return AvisoAoCliente.Gravar(_db, itens[0].UserId, titulo, corpo, itens[0].Product?.ImageUrl);
    }

    /// <summary>
    /// Chave "avisos-pra-equipe": Pix de pedido do site caiu → sininho pra loja separar o pedido
    /// (antes só o cliente sabia; a loja descobria abrindo Pré-vendas ou pelo e-mail do Inter).
    /// Gravado na transação da baixa; o push sai depois do commit.
    /// </summary>
    private async Task<AvisoDaEquipe?> AvisarEquipePedidoPagoAsync(PixCobranca pix, Guid groupId)
    {
        if (!await EquipeDaLoja.AvisosPraEquipeAsync(_db)) return null;
        var equipe = await EquipeDaLoja.QuemRecebeAsync(_db);
        if (equipe.Count == 0) return null;

        var cliente = await _db.ProductReservations.AsNoTracking()
            .Where(r => r.ReservationGroupId == groupId)
            .Select(r => r.User!.Name)
            .FirstOrDefaultAsync();
        var quem   = string.IsNullOrWhiteSpace(cliente) ? "Um cliente" : cliente;
        var valor  = (pix.ValorEmCentavos / 100m).ToString("C", new System.Globalization.CultureInfo("pt-BR"));
        var titulo = $"Pix pago: pedido de {quem}";
        var corpo  = $"{quem} pagou {valor} no Pix pelo site. Separe o pedido: ele aguarda retirada em Pré-vendas.";

        EquipeDaLoja.Avisar(_db, equipe, titulo, corpo, "/admin/reservas");
        return new AvisoDaEquipe(EquipeDaLoja.QuemOuve(equipe, titulo).Select(m => m.Id).ToList(), titulo, corpo);
    }

    /// <summary>Tira do estoque de novo o item de um pedido reativado (mesmo decremento
    /// atômico da criação). false = não tem mais estoque, o item fica cancelado.</summary>
    private async Task<bool> TirarDoEstoqueAsync(ProductReservation r)
    {
        var baixado = r.VariantId.HasValue
            ? await _db.ProductVariants
                .Where(v => v.Id == r.VariantId.Value && v.StockQuantity >= r.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(v => v.StockQuantity, v => v.StockQuantity - r.Quantity))
            : await _db.Products
                .Where(p => p.Id == r.ProductId && p.StockQuantity >= r.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity - r.Quantity));
        return baixado > 0;
    }

    /// <summary>Sininho pros admins: Pix da comanda caiu, mas a comanda mudou depois do QR e ficou aberta.
    /// Gravado na mesma transação da baixa (o SaveChanges vem depois do switch).</summary>
    private async Task AvisarAdminsPixDeComandaAlterada(PixCobranca pix, string? cliente, int faltaEmCentavos)
    {
        var br    = new System.Globalization.CultureInfo("pt-BR");
        var quem  = string.IsNullOrWhiteSpace(cliente) ? "um cliente" : cliente;
        var pago  = (pix.ValorEmCentavos / 100m).ToString("C", br);
        var resto = faltaEmCentavos >= 0
            ? $"falta {(faltaEmCentavos / 100m).ToString("C", br)}"
            : $"o Pix passou {(-faltaEmCentavos / 100m).ToString("C", br)} do total";
        var corpo = $"A comanda de {quem} recebeu {pago} no Pix, mas mudou depois do QR ({resto}). " +
                    "Ela continua aberta: feche registrando o Pix já recebido e o restante.";

        // Chave "avisos-pra-equipe": também quem cuida de comandas (desligada, só admins)
        EquipeDaLoja.Avisar(_db, await EquipeDaLoja.QuemRecebeAsync(_db, Permissao.Comandas),
            "Pix de comanda: conferir o fechamento", corpo, "/admin/dashboard");
    }

    /// <summary>Sininho pros admins: Pix caiu num pedido já cancelado (reativado ou reembolso pendente).</summary>
    private async Task AvisarAdminsPixDePedidoCanceladoAsync(PixCobranca pix, string? cliente, int reativados, int semEstoque)
    {
        var quem  = string.IsNullOrWhiteSpace(cliente) ? "Um cliente" : cliente;
        var valor = (pix.ValorEmCentavos / 100m).ToString("C", new System.Globalization.CultureInfo("pt-BR"));
        var (titulo, corpo) = semEstoque > 0
            ? ("Pix pago de pedido cancelado: reembolso pendente",
               $"{quem} pagou {valor} num pedido que estava cancelado e {semEstoque} item(ns) não têm mais estoque" +
               (reativados > 0 ? $" ({reativados} voltou como pago)" : "") +
               ". Separe o produto ou devolva o valor pelo Inter.")
            : ("Pix pago de pedido cancelado: pedido reativado",
               $"{quem} pagou {valor} num pedido que estava cancelado. O pedido voltou como pago e aguarda retirada.");

        EquipeDaLoja.Avisar(_db, await EquipeDaLoja.QuemRecebeAsync(_db), titulo, corpo, "/admin/reservas");
    }
}
