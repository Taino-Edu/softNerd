using System.Text.Json;
using System.Collections.Concurrent;
using CardGameStore.Configuration;
using CardGameStore.Data;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Interfaces;
using CardGameStore.Services.Pedidos;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Services.Implementations;

/// <summary>
/// Regra única de geração do Pix de reserva. Controllers, WhatsApp e futuras
/// automações passam por aqui para não haver divergência de valor ou cobrança.
/// </summary>
public sealed class ReservationPixService : IReservationPixService
{
    private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> GroupLocks = new();

    /// <summary>Cobrança que vence em menos que isso não é reaproveitada — o cliente não daria tempo de pagar.</summary>
    internal static readonly TimeSpan FolgaMinima = TimeSpan.FromMinutes(5);

    /// <summary>
    /// A mesma trava por pedido que o GerarAsync usa. Quem soma itens num pedido (carrinho com a
    /// chave pedido-pix-junto) segura ela enquanto derruba o Pix antigo e move os itens: um "Gerar
    /// Pix" no meio espera e já sai com o total. Uma instância só da API em produção.
    /// </summary>
    public static async Task<IDisposable> TravarPedidoAsync(Guid groupId, CancellationToken ct = default)
    {
        var gate = GroupLocks.GetOrAdd(groupId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(ct);
        return new Liberar(gate);
    }

    private sealed class Liberar(SemaphoreSlim gate) : IDisposable
    {
        private int _feito;
        public void Dispose() { if (Interlocked.Exchange(ref _feito, 1) == 0) gate.Release(); }
    }

    private readonly AppDbContext _db;
    private readonly InterSyncService _inter;
    private readonly FuncionalidadesService? _funcionalidades;

    /// <param name="funcionalidades">Sem ele (testes antigos), o Pix cobra o preço cheio — o jeito antigo.</param>
    public ReservationPixService(AppDbContext db, InterSyncService inter, FuncionalidadesService? funcionalidades = null)
    {
        _db = db;
        _inter = inter;
        _funcionalidades = funcionalidades;
    }

    /// <summary>Desconto em centavos sobre o total — a mesma conta do "Registrar pagamento" da tela.</summary>
    internal static int DescontoDoPercentual(int totalEmCentavos, int percent) =>
        (int)Math.Round(totalEmCentavos * percent / 100m, MidpointRounding.AwayFromZero);

    /// <summary>Itens do pedido que o Pix cobra: pré-venda ativa e ainda não paga.</summary>
    internal static bool EntraNoPix(ProductReservation r) =>
        r.Kind == "pre_venda" && r.Status == "active" && r.ExpiresAt is not null;

    public async Task<ReservationPixResult> GerarAsync(
        Guid groupId,
        Guid solicitanteId,
        bool podeGerarParaTerceiros = false,
        int? descontoPercent = null,
        CancellationToken cancellationToken = default)
    {
        // Duas mensagens "PIX" quase simultâneas não podem criar duas cobranças
        // no Inter. Há uma única instância da API em produção, então o lock por
        // grupo cobre a janela entre consultar e persistir a cobrança.
        var gate = GroupLocks.GetOrAdd(groupId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            var items = await _db.ProductReservations
                .Include(r => r.Product)
                .Include(r => r.Variant)
                .Include(r => r.User)
                .Where(r => r.ReservationGroupId == groupId)
                .ToListAsync(cancellationToken);

            if (items.Count == 0)
                return ReservationPixResult.Fail(StatusCodes.Status404NotFound, "Reserva não encontrada.");

            if (items[0].UserId != solicitanteId && !podeGerarParaTerceiros)
                return ReservationPixResult.Fail(StatusCodes.Status403Forbidden, "Esta reserva pertence a outro cliente.");

            var preVendas = items.Where(r => r.Kind == "pre_venda" && r.Status == "active").ToList();
            if (preVendas.Count == 0)
                return ReservationPixResult.Fail(StatusCodes.Status400BadRequest,
                    "Itens de fila não cobram — o Pix é gerado quando o produto chegar.");

            // Item cancelado do carrinho não trava o resto, e o que já foi pago não entra de novo
            // na cobrança.
            preVendas = preVendas.Where(EntraNoPix).ToList();
            if (preVendas.Count == 0)
                return ReservationPixResult.Fail(StatusCodes.Status400BadRequest, "Este pedido já está pago.");

            // Cobra o preço congelado no pedido; com a chave pix-pedido-com-desconto, menos o desconto do
            // Pix que a loja anuncia (a mesma conta da vitrine). O desconto fica gravado na cobrança.
            var valorEmCentavos = preVendas.Sum(r => PedidoVendaService.PrecoDoPedido(r) * r.Quantity);
            int? descontoPix = null;
            if (descontoPercent is { } percent)
            {
                // Escolhido pela loja na hora de gerar: vale ele, inclusive o 0% (Maikon, 18/12)
                var desconto = DescontoDoPercentual(valorEmCentavos, percent);
                if (desconto > 0) { valorEmCentavos -= desconto; descontoPix = desconto; }
                if (valorEmCentavos <= 0)
                    return ReservationPixResult.Fail(StatusCodes.Status400BadRequest,
                        "Com esse desconto não sobra valor pra cobrar no Pix.");
            }
            else if (_funcionalidades is not null && await _funcionalidades.LigadaAsync(Funcionalidades.PixPedidoComDesconto))
            {
                var (cobrar, desconto) = await DescontoPixPedido.CalcularAsync(_db, preVendas, cancellationToken);
                // Desconto de 100% (ou item barato arredondado a zero): não existe Pix de R$ 0 — e voltar
                // pro preço cheio cobraria o que a loja disse que era de graça (Codex, #148).
                if (desconto > 0 && cobrar <= 0)
                    return ReservationPixResult.Fail(StatusCodes.Status400BadRequest,
                        "Com o desconto do Pix este pedido sai sem custo — combine a retirada na loja.");
                if (desconto > 0) { valorEmCentavos = cobrar; descontoPix = desconto; }
            }

            // Idempotência financeira: pedir PIX de novo devolve a cobrança aberta. Vencida não: no Inter ela segue "ATIVA" depois do prazo, mas o banco do cliente recusa
            // o QR ("O QR Code não é válido") — era o QR morto que voltava pra quem pagava no dia
            // seguinte. Antes de chegar aqui, o PedidoCobrancaService já conferiu e derrubou a vencida,
            // pra não ficarem dois QRs pagáveis.
            var limite = DateTime.UtcNow.Add(FolgaMinima);
            var pixAtivo = await _db.PixCobrancas
                .Where(p => p.ReservationGroupId == groupId
                         && p.Status == "ATIVA"
                         && (p.ExpiraEm == null || p.ExpiraEm > limite))
                .OrderByDescending(p => p.CriadoEm)
                .FirstOrDefaultAsync(cancellationToken);

            if (pixAtivo is not null)
            {
                // O de outro valor já foi derrubado pelo PedidoCobrancaService; se apareceu um agora, o cliente
                // gerou no meio — devolver esse faria a loja mandar um QR sem o desconto que escolheu.
                if (descontoPercent is not null && pixAtivo.ValorEmCentavos != valorEmCentavos)
                    return ReservationPixResult.Fail(StatusCodes.Status409Conflict,
                        "Outro Pix deste pedido foi gerado agora mesmo, com outro valor. Gere de novo.");
                return ReservationPixResult.Ok(pixAtivo, reused: true);
            }

            var cfg = await _db.IntegrationConfigs
                .FirstOrDefaultAsync(c => c.Source == "inter", cancellationToken);
            if (cfg is null)
                return ReservationPixResult.Fail(StatusCodes.Status400BadRequest,
                    "Pagamento Pix indisponível no momento — pague na retirada.");

            var user = items[0].User;
            var cpf = user?.Cpf?.Length == 11 ? user.Cpf : null;
            var result = await _inter.CriarCobrancaAsync(
                cfg, valorEmCentavos, user?.Name, cpf, $"Pré-venda — {preVendas.Count} item(ns)");

            if (result.Error is not null)
                return ReservationPixResult.Fail(StatusCodes.Status422UnprocessableEntity, result.Error);

            var pix = new PixCobranca
            {
                Origem = PixCobrancaOrigem.Reserva,
                ReservationGroupId = groupId,
                ReservationItemIdsJson = JsonSerializer.Serialize(preVendas.Select(r => r.Id)),
                TxId = result.TxId!,
                ValorEmCentavos = valorEmCentavos,
                DescontoEmCentavos = descontoPix,
                Status = result.Status ?? "ATIVA",
                PixCopiaCola = result.PixCopiaCola,
                ImagemQrCode = result.ImagemQrCode,
                NomeDevedor = user?.Name,
                CriadoPorAdminId = solicitanteId,
                ExpiraEm = result.ExpiraEm,
            };

            _db.PixCobrancas.Add(pix);
            await _db.SaveChangesAsync(cancellationToken);
            return ReservationPixResult.Ok(pix, reused: false);
        }
        finally
        {
            gate.Release();
        }
    }
}
