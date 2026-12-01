// =============================================================================
// GastoDoClientePorOrigemTests.cs — relatório de clientes: o gasto de vendas avulsas
// separado em balcão (PDV), pedido do site e pré-venda, como no Financeiro.
// =============================================================================

using CardGameStore.Services.Implementations;
using static CardGameStore.Services.Implementations.VendaAvulsaService;

namespace CardGameStore.Tests.Services;

public class GastoDoClientePorOrigemTests
{
    private static readonly Guid Ana   = Guid.NewGuid();
    private static readonly Guid Bruno = Guid.NewGuid();

    private static LinhaVendaCliente Venda(Guid cliente, int centavos, string? origem = null,
        bool preVenda = false, string forma = "Pix", string? segunda = null, int segundoValor = 0,
        int dia = 1) =>
        new(cliente, new DateTime(2026, 11, dia, 15, 0, 0, DateTimeKind.Utc), centavos,
            forma, segunda, segundoValor, origem, preVenda);

    [Fact]
    public void SeparaBalcaoSiteEPreVenda_EASomaFechaComOTotal()
    {
        var r = AgregarPorCliente(
        [
            Venda(Ana, 10_000),                                  // balcão
            Venda(Ana, 25_000, origem: "Reserva"),               // pedido do site
            Venda(Ana, 40_000, origem: "Reserva", preVenda: true), // pré-venda
            Venda(Ana,  5_000, origem: ""),                      // balcão (origem vazia)
        ], formaPagamento: null).Single();

        r.BalcaoCents.Should().Be(15_000);
        r.SiteCents.Should().Be(25_000);
        r.PreVendaCents.Should().Be(40_000);
        r.GastoCents.Should().Be(80_000);
        (r.BalcaoCents + r.SiteCents + r.PreVendaCents).Should().Be(r.GastoCents);
        r.Compras.Should().Be(4);
    }

    [Fact]
    public void CadaClienteTemSuaConta_EUltimaCompraEhAMaisRecente()
    {
        var r = AgregarPorCliente(
        [
            Venda(Ana,   1_000, dia: 3),
            Venda(Ana,   2_000, origem: "Reserva", preVenda: true, dia: 20),
            Venda(Bruno, 7_000, dia: 10),
        ], formaPagamento: null).ToDictionary(x => x.UserId);

        r[Ana].GastoCents.Should().Be(3_000);
        r[Ana].PreVendaCents.Should().Be(2_000);
        r[Ana].UltimaCompra.Day.Should().Be(20);
        r[Bruno].GastoCents.Should().Be(7_000);
        r[Bruno].BalcaoCents.Should().Be(7_000);
    }

    [Theory]
    [InlineData(null,      false, "Balcao")]
    [InlineData("",        true,  "Balcao")]   // produto de pré-venda vendido no balcão continua balcão
    [InlineData("Reserva", false, "Site")]
    [InlineData("Reserva", true,  "PreVenda")]
    public void OrigemDaVenda_MesmaRegraDoFinanceiro(string? origem, bool preVenda, string esperado) =>
        OrigemDaVenda(origem, preVenda).Should().Be(esperado);

    [Fact]
    public void ComFiltroDeForma_CadaOrigemLevaSoAParteNaquelaForma()
    {
        // Pedido do site de R$ 100: R$ 70 no cartão + R$ 30 no Pix
        var r = AgregarPorCliente(
        [
            Venda(Ana, 10_000, origem: "Reserva", forma: "Cartão de Crédito", segunda: "Pix", segundoValor: 3_000),
            Venda(Ana,  5_000, forma: "Pix"),
        ], formaPagamento: "Pix").Single();

        r.SiteCents.Should().Be(3_000);
        r.BalcaoCents.Should().Be(5_000);
        r.GastoCents.Should().Be(8_000);
    }
}
