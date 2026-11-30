// =============================================================================
// PdvPixService.cs — QR Code do Pix no PDV (chave "pdv-pix-qr")
//
// O caixa monta a venda e escolhe Pix (inteiro ou numa parte da divisão): sai uma cobrança
// no Inter com o valor que a venda vai gravar (mesmo cálculo do RegisterAsync — preço,
// promoção, grade, desconto, divisão). A venda NÃO é gravada ainda: ela vai junto com a
// cobrança (pix_cobrancas.venda_avulsa_pedido) e só entra quando o Pix cai — pela tela do
// PDV ou pelo robô da reconciliação, se a tela fechou antes. Fechar o QR sem pagar derruba
// a cobrança no banco.
//
// Idempotência: claim atômico em pix_cobrancas.venda_avulsa_id ("registrando:<txid>") e o
// txid gravado na venda (Mongo) — tela, robô e "verificar" juntos nunca geram duas vendas.
// Mesmo padrão do PedidoVendaService (pedido do site).
// =============================================================================

using System.Text.Json;
using CardGameStore.Data;
using CardGameStore.DTOs;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using PaymentMethod = CardGameStore.Models.MongoDB.PaymentMethod;

namespace CardGameStore.Services.Implementations;

/// <summary>Cobrança do PDV pra tela: o QR e quanto ele cobra.</summary>
public sealed record PdvPixCobrancaDto(
    string TxId, string Status, string? PixCopiaCola, string? ImagemQrCode, DateTime? ExpiraEm, decimal ValorEmReais);

/// <summary>Como está o Pix do PDV. Venda preenchida = pagou e a venda entrou. Erro = pagou e a venda não entrou.</summary>
public sealed record PdvPixStatusDto(string Status, VendaAvulsaDto? Venda, string? Erro);

public class PdvPixException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

/// <summary>A venda montada no caixa, guardada com a cobrança até o Pix cair. Pendencia = a venda
/// entrou, mas a outra parte do pagamento (cashback, pontos, crediário) falhou — fica gravada pra
/// qualquer conferência seguinte (tela ou robô) continuar mostrando, em vez de dar como resolvido.</summary>
internal sealed record VendaPdvGuardada(VendaAvulsaRequest Venda, string Vendedor, string? Pendencia = null);

/// <summary>
/// Grava a venda do PDV quando o Pix dela cai. Separado do <see cref="PdvPixService"/> porque a
/// reconciliação chama este (e o PdvPixService chama a reconciliação).
/// </summary>
public class PdvPixVendaService(AppDbContext db, IVendaAvulsaService vendas, ILogger<PdvPixVendaService> logger)
{
    public const string Registrando = "registrando:";

    /// <summary>Monta a venda guardada na cobrança (JSON da coluna venda_avulsa_pedido).</summary>
    internal static string Guardar(VendaAvulsaRequest venda, string vendedor) =>
        JsonSerializer.Serialize(new VendaPdvGuardada(venda, vendedor));

    /// <summary>
    /// Pix do PDV pago: grava a venda (uma só). Devolve a venda — também quando outro caminho já
    /// gravou — ou o motivo de não ter gravado. (null, null) = outro caminho está gravando agora.
    /// (venda, erro) = a venda entrou, mas o que vem depois dela (cashback, pontos, crediário) falhou.
    /// </summary>
    public async Task<(VendaAvulsaDto? Venda, string? Erro)> RegistrarVendaDoPagamentoAsync(PixCobranca pix)
    {
        if (pix.Origem != PixCobrancaOrigem.VendaAvulsa || pix.PagoEm is null
            || string.IsNullOrWhiteSpace(pix.VendaAvulsaPedidoJson))
            return (null, null);

        var marca = Registrando + pix.TxId;
        var claimed = await db.PixCobrancas
            .Where(p => p.Id == pix.Id && p.VendaAvulsaId == null)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.VendaAvulsaId, marca));
        if (claimed == 0)
        {
            // Já gravada (ou sendo gravada agora pelo robô/tela): devolve o que existir, com a
            // pendência se a gravação deixou uma (relida do banco: quem gravou pode ter sido outro).
            var existente = await vendas.BuscarVendaDoPixAsync(pix.TxId);
            if (existente is null) return (null, null);
            var json = await db.PixCobrancas.AsNoTracking().Where(p => p.Id == pix.Id)
                .Select(p => p.VendaAvulsaPedidoJson).FirstOrDefaultAsync();
            var pendente = Ler(json)?.Pendencia;
            return (existente, pendente is null ? null : MensagemDaPendencia(pendente));
        }

        var guardada = Ler(pix.VendaAvulsaPedidoJson);
        if (guardada?.Venda is null)
        {
            logger.LogError("Pix {TxId} do PDV pago, mas a venda guardada não pôde ser lida.", pix.TxId);
            return (null, "O Pix foi pago, mas a venda guardada com ele não pôde ser lida.");
        }

        var request = guardada.Venda;
        request.PixTxId = pix.TxId;
        try
        {
            var venda = await vendas.RegisterAsync(request, pix.CriadoPorAdminId, guardada.Vendedor);
            await Vincular(pix, marca, venda.Id);

            var noPix = venda.PaymentMethod == PaymentMethod.Pix
                ? venda.TotalInCents - venda.SecondPaymentAmountInCents
                : venda.SecondPaymentAmountInCents;
            if (noPix != pix.ValorEmCentavos)
                logger.LogWarning("Venda {VendaId} do PDV saiu com {Venda} centavos no Pix e o QR {TxId} cobrou {Pix} (preço mudou entre o QR e o pagamento?).",
                    venda.Id, noPix, pix.TxId, pix.ValorEmCentavos);
            return (venda, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Pix {TxId} do PDV pago, mas a venda não foi registrada.", pix.TxId);

            // A venda chegou a entrar no Mongo antes do erro? Então ela vale — liberar o claim
            // faria a próxima conferência vender de novo. Sem conseguir conferir, o claim fica
            // (ninguém grava em dobro) e o Vigia avisa a loja.
            try
            {
                var gravada = await vendas.BuscarVendaDoPixAsync(pix.TxId);
                if (gravada is not null)
                {
                    // A venda entrou, mas a outra parte do pagamento (cashback, pontos, crediário) não:
                    // não é sucesso. A tela mostra e a loja é avisada — a cobrança já tem venda, então
                    // a próxima conferência não repetiria o aviso.
                    var pendencia = ex is InvalidOperationException ? ex.Message : "erro ao lançar a outra parte do pagamento";
                    var comPendencia = JsonSerializer.Serialize(guardada with { Pendencia = pendencia });
                    await db.PixCobrancas.Where(p => p.Id == pix.Id)
                        .ExecuteUpdateAsync(s => s.SetProperty(p => p.VendaAvulsaPedidoJson, comPendencia));
                    pix.VendaAvulsaPedidoJson = comPendencia;
                    await Vincular(pix, marca, gravada.Id);
                    await AvisarPendenciaAsync(pix, gravada, pendencia);
                    return (gravada, MensagemDaPendencia(pendencia));
                }
            }
            catch (Exception ex2)
            {
                logger.LogError(ex2, "Não deu pra conferir se a venda do Pix {TxId} foi gravada; claim mantido.", pix.TxId);
                return (null, "O Pix foi pago, mas não deu pra confirmar se a venda entrou. Confira em Vendas antes de registrar de novo.");
            }

            await db.PixCobrancas
                .Where(p => p.Id == pix.Id && p.VendaAvulsaId == marca)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.VendaAvulsaId, (string?)null));
            var motivo = ex is InvalidOperationException ? ex.Message : "erro ao gravar a venda";
            return (null, $"O Pix foi pago, mas a venda não entrou ({motivo}). Registre a venda como Pix, sem QR.");
        }
    }

    private static VendaPdvGuardada? Ler(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<VendaPdvGuardada>(json); }
        catch (JsonException) { return null; }
    }

    private static string MensagemDaPendencia(string pendencia) =>
        $"O Pix foi pago e a venda entrou, mas a outra parte do pagamento não foi lançada ({pendencia}). " +
        "Receba essa parte do cliente e corrija a forma de pagamento da venda.";

    private async Task AvisarPendenciaAsync(PixCobranca pix, VendaAvulsaDto venda, string pendencia)
    {
        try
        {
            EquipeDaLoja.Avisar(db, await EquipeDaLoja.QuemRecebeAsync(db, Permissao.Pdv),
                "Venda do Pix com pendência",
                $"O Pix de {Common.Dinheiro.Brl(pix.ValorEmReais)} de {venda.ClientName ?? "um cliente"} caiu e a venda entrou, " +
                $"mas a outra parte do pagamento não foi lançada: {pendencia}. Confira a venda no PDV.",
                "/admin/venda-avulsa");
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Aviso da pendência da venda {VendaId} (Pix {TxId}) não saiu.", venda.Id, pix.TxId);
        }
    }

    private async Task Vincular(PixCobranca pix, string marca, string vendaId)
    {
        await db.PixCobrancas
            .Where(p => p.Id == pix.Id && p.VendaAvulsaId == marca)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.VendaAvulsaId, vendaId));
        pix.VendaAvulsaId = vendaId;
    }
}

/// <summary>Gera, confere e derruba o Pix do PDV.</summary>
public class PdvPixService(
    AppDbContext db, InterSyncService inter, IVendaAvulsaService vendas,
    IPixReconciliationService reconciliacao, PdvPixVendaService vendaDoPix, ILogger<PdvPixService> logger)
{
    public async Task<PdvPixCobrancaDto> GerarAsync(VendaAvulsaRequest request, Guid adminId, string vendedor)
    {
        // Mesma validação e conta da venda: estoque, grade, desconto, divisão. Erro sai como 400.
        var totais = await vendas.CalcularAsync(request);
        var valor = totais.ValorNoPix;
        if (valor <= 0)
            throw new PdvPixException(totais.TotalEmCentavos <= 0
                ? "A venda está zerada — não há o que cobrar no Pix."
                : "Esta venda não tem parte paga no Pix.", 400);

        var cfg = await db.IntegrationConfigs.FirstOrDefaultAsync(c => c.Source == "inter")
            ?? throw new PdvPixException("Integração com o Inter não configurada em /admin/integracoes.", 400);

        string? nome = string.IsNullOrWhiteSpace(request.ClientName) ? null : request.ClientName.Trim();
        string? cpf = null;
        if (request.UserId is { } userId)
        {
            var cliente = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
            nome ??= cliente?.Name;
            cpf = cliente?.Cpf?.Length == 11 ? cliente.Cpf : null;
        }

        var result = await inter.CriarCobrancaAsync(cfg, valor, nome, cpf, "Santuário Nerd — Venda no balcão");
        if (result.Error is not null)
            throw new PdvPixException(result.Error, 422);

        var pix = new PixCobranca
        {
            Origem                = PixCobrancaOrigem.VendaAvulsa,
            TxId                  = result.TxId!,
            ValorEmCentavos       = valor,
            Status                = result.Status ?? "ATIVA",
            PixCopiaCola          = result.PixCopiaCola,
            ImagemQrCode          = result.ImagemQrCode,
            NomeDevedor           = nome,
            CriadoPorAdminId      = adminId,
            ExpiraEm              = result.ExpiraEm,
            VendaAvulsaPedidoJson = PdvPixVendaService.Guardar(request, vendedor),
        };
        db.PixCobrancas.Add(pix);
        await db.SaveChangesAsync();

        // Só o txid (gerado aqui, não pelo corpo da requisição): valor e vendedor ficam gravados na cobrança.
        logger.LogInformation("Pix do PDV {TxId} gerado.", pix.TxId);
        return Dto(pix);
    }

    public async Task<PdvPixStatusDto> StatusAsync(string txId, Guid adminId)
    {
        var pix = await BuscarAsync(txId);
        if (pix.PagoEm is null)
        {
            // A baixa mora no PixReconciliationService — mesmo caminho do robô.
            var conferida = await reconciliacao.ReconciliarAsync(pix, adminId);
            if (conferida.Error is not null) throw new PdvPixException(conferida.Error, 422);
            if (pix.PagoEm is null) return new PdvPixStatusDto(pix.Status, null, null);
        }

        // Pago: a venda normalmente já entrou na baixa; aqui só devolve (ou tenta de novo, se falhou).
        var (venda, erro) = await vendaDoPix.RegistrarVendaDoPagamentoAsync(pix);
        return new PdvPixStatusDto("CONCLUIDA", venda, erro);
    }

    /// <summary>
    /// Caixa fechou o QR sem receber: derruba a cobrança no Inter, pra ninguém pagar um Pix que a
    /// loja não espera mais. Confere antes — se o cliente acabou de pagar, a venda entra.
    /// </summary>
    public async Task<PdvPixStatusDto> CancelarAsync(string txId, Guid adminId)
    {
        var status = await StatusAsync(txId, adminId);
        if (status.Status == "CONCLUIDA" || status.Status != "ATIVA") return status;

        var pix = await BuscarAsync(txId);
        var cfg = await db.IntegrationConfigs.FirstOrDefaultAsync(c => c.Source == "inter")
            ?? throw new PdvPixException("Integração com o Inter não configurada.", 400);
        // txid da cobrança no banco, não o da URL (o Inter loga o que recebe)
        var removida = await inter.RemoverCobrancaAsync(cfg, pix.TxId);

        // Vencida não é mais pagável: encerra aqui mesmo se o Inter não responder. No prazo, não —
        // encerrar só aqui deixaria o QR aceitando um pagamento que ninguém espera.
        var jaVenceu = pix.ExpiraEm is not null && pix.ExpiraEm <= DateTime.UtcNow;
        if (removida.Error is not null && !jaVenceu)
            throw new PdvPixException(
                "Não deu pra cancelar o Pix no banco agora — o cliente ainda conseguiria pagar. Tente de novo em instantes.", 422);

        pix.Status = removida.Status ?? "REMOVIDA_PELO_USUARIO_RECEBEDOR";
        await db.SaveChangesAsync();
        // txid do banco (não o da URL): log não carrega valor digitado por quem chamou
        logger.LogInformation("Pix do PDV {TxId} cancelado pelo caixa.", pix.TxId);
        return new PdvPixStatusDto(pix.Status, null, null);
    }

    private async Task<PixCobranca> BuscarAsync(string txId) =>
        await db.PixCobrancas.FirstOrDefaultAsync(p => p.TxId == txId && p.Origem == PixCobrancaOrigem.VendaAvulsa)
        ?? throw new PdvPixException("Cobrança não encontrada.", 404);

    private static PdvPixCobrancaDto Dto(PixCobranca pix) =>
        new(pix.TxId, pix.Status, pix.PixCopiaCola, pix.ImagemQrCode, pix.ExpiraEm, pix.ValorEmReais);
}
