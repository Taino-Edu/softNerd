using CardGameStore.Data;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Implementations;
using CardGameStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CardGameStore.Tests.Services;

public sealed class PontosServiceTests : IDisposable
{
    private readonly AppDbContext db = new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=:memory:").Options);
    private readonly User cliente = new() { Name = "Ana", Email = "ana@example.com", IsActive = true, Role = UserRole.Customer };
    private readonly DateTime inicio = new(2026, 12, 1, 15, 35, 0, DateTimeKind.Utc);
    // 06/02 02:59:59.999999 UTC ainda é 05/02 em Brasília.
    private static readonly DateTime FimDezembro = new DateTime(2027, 2, 6, 3, 0, 0, DateTimeKind.Utc).AddTicks(-10);
    private static readonly DateTime FimJaneiro = new DateTime(2027, 3, 6, 3, 0, 0, DateTimeKind.Utc).AddTicks(-10);
    private readonly PontosService pontos;
    private readonly Mock<IEmailService> email = new();
    private readonly Mock<IPushService> push = new();

    public PontosServiceTests()
    {
        db.Database.OpenConnection();
        db.Database.EnsureCreated();
        db.Users.Add(cliente);
        db.SaveChanges();
        pontos = new(db);
    }

    public void Dispose() => db.Dispose();

    private async Task Ganhar(int qtd, DateTime quando, string origem = "Admin")
    {
        var conta = await pontos.AbrirAsync(cliente, origem, null, quando);
        conta.Creditar(qtd);
        await db.SaveChangesAsync();
    }

    [Fact]
    public void MesDoCredito_EViradaDoAno_SeguemBrasilia()
    {
        var virada = new DateTime(2027, 1, 1, 3, 0, 0, DateTimeKind.Utc);
        Assert.Equal(FimDezembro, PontosService.VencimentoMensal(inicio));
        Assert.Equal(FimDezembro, PontosService.VencimentoMensal(virada.AddTicks(-1)));
        Assert.Equal(FimJaneiro, PontosService.VencimentoMensal(virada));
        for (int mes = 0; mes < 48; mes++)
        {
            var ultimoInstante = virada.AddMonths(mes).AddTicks(-1);
            Assert.True(PontosService.VencimentoMensal(ultimoInstante) - ultimoInstante >= TimeSpan.FromDays(30));
        }
    }

    [Fact]
    public async Task MesmoMes_AgrupaNoAvisoEMantemMovimentosSeparados()
    {
        await Ganhar(100, inicio, "Comanda 1");
        await Ganhar(50, inicio.AddDays(30), "PDV 2");
        await Ganhar(20, inicio.AddMonths(1), "PDV 3");
        Assert.Equal(170, cliente.PointsBalance);
        Assert.Equal(150, await pontos.QuantidadeProximoVencimentoAsync(cliente));
        Assert.Equal(3, await db.PontosMovimentos.CountAsync());
        Assert.Equal(2, await db.PontosLotes.CountAsync(l => l.VenceEm == FimDezembro));
    }

    [Fact]
    public async Task VenceNoInstanteExato_SoORestanteDoPrimeiroGanho()
    {
        await Ganhar(3000, inicio);
        await Ganhar(100, inicio.AddMonths(1));
        Assert.Equal(FimDezembro, cliente.PointsExpiresAt);
        var conta = await pontos.AbrirAsync(cliente, "Comanda 1", null, FimDezembro.AddSeconds(-1));
        conta.Debitar(2000);
        await db.SaveChangesAsync();
        var vencido = await pontos.AbrirAsync(cliente, "PDV 2", null, FimDezembro.AddTicks(10));
        Assert.Equal(100, cliente.PointsBalance);
        Assert.Equal(FimJaneiro, cliente.PointsExpiresAt);
        Assert.Throws<InvalidOperationException>(() => vencido.Debitar(101));
        await db.SaveChangesAsync();
        Assert.Equal(-1000, (await db.PontosMovimentos.SingleAsync(m => m.Tipo == "Expiração")).Quantidade);
        Assert.Equal(100, await db.PontosMovimentos.SumAsync(m => m.Quantidade));
    }

    [Fact]
    public async Task ReservaEmDoisLotes_DevolverNaoReviveOVencido()
    {
        await Ganhar(100, inicio);
        await Ganhar(50, inicio.AddMonths(1));
        var conta = await pontos.AbrirAsync(cliente, "Comanda 1", null, inicio.AddMonths(1).AddDays(2));
        conta.Debitar(120, "Reserva");
        await db.SaveChangesAsync();
        Assert.Equal(30, cliente.PointsBalance);
        Assert.Equal(FimJaneiro, cliente.PointsExpiresAt);
        conta = await pontos.AbrirAsync(cliente, "Comanda 1", null, FimDezembro.AddSeconds(1));
        await conta.DevolverAsync(120);
        await db.SaveChangesAsync();
        Assert.Equal(50, cliente.PointsBalance);
        Assert.Equal(FimJaneiro, cliente.PointsExpiresAt);
    }

    [Fact]
    public async Task EstornoDePagamentoMisto_RestauraLoteOriginalESoRetiraGanhoDaVenda()
    {
        await Ganhar(3000, inicio);
        var conta = await pontos.AbrirAsync(cliente, "PDV 3", null, inicio.AddDays(1));
        conta.Debitar(2000);
        conta.Creditar(42);
        await db.SaveChangesAsync();
        conta = await pontos.AbrirAsync(cliente, "PDV 3", null, inicio.AddDays(2));
        await conta.EstornarAsync(2000, 42, inicio.AddDays(1));
        await db.SaveChangesAsync();
        Assert.Equal(3000, cliente.PointsBalance);
        Assert.Equal(FimDezembro, cliente.PointsExpiresAt);
        Assert.Equal(3000, await db.PontosMovimentos.SumAsync(m => m.Quantidade));
    }

    [Fact]
    public async Task LegadoValido_ImportaUmaVezComOPrazoDoMes()
    {
        // Vencia 1h depois da virada: compra nova não renova mais, então ganha o ciclo de dezembro.
        cliente.PointsBalance = 3000;
        cliente.PointsExpiresAt = inicio.AddHours(1);
        await db.SaveChangesAsync();
        await Ganhar(2, inicio);
        await Ganhar(3, inicio.AddMinutes(15));
        Assert.Equal(FimDezembro, cliente.PointsExpiresAt);
        await pontos.AbrirAsync(cliente, "Sistema", null, inicio.AddHours(1));
        await db.SaveChangesAsync();
        Assert.Equal(3005, cliente.PointsBalance);
        var importado = await db.PontosMovimentos.SingleAsync(m => m.Tipo == "Saldo inicial");
        Assert.Equal((3000, FimDezembro), (importado.Quantidade, importado.VenceEm));
    }

    [Fact]
    public async Task LegadoVencido_ContinuaVencido()
    {
        cliente.PointsBalance = 700;
        cliente.PointsExpiresAt = inicio.AddDays(-2);
        await db.SaveChangesAsync();
        await Ganhar(5, inicio);
        Assert.Equal(5, cliente.PointsBalance);
        Assert.Equal(-700, (await db.PontosMovimentos.SingleAsync(m => m.Tipo == "Expiração")).Quantidade);
    }

    [Fact]
    public async Task LegadoComChaveDesligada_MantemOPrazoQueTinha()
    {
        using var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        var chaves = new FuncionalidadesService(db, cache);
        await chaves.DefinirAsync(CardGameStore.Configuration.Funcionalidades.PontosPorGanho, false, Guid.NewGuid());
        cliente.PointsBalance = 300;
        cliente.PointsExpiresAt = inicio.AddDays(3);
        await db.SaveChangesAsync();
        await new PontosService(db, chaves).AbrirAsync(cliente, "Sistema", null, inicio);
        await db.SaveChangesAsync();
        Assert.Equal(inicio.AddDays(3), cliente.PointsExpiresAt);
    }

    [Fact]
    public async Task AvisosAgrupamSaldoRestante_SemRepetirEExpiramMesmoForaDoHorario()
    {
        await Ganhar(100, inicio);
        await Ganhar(20, inicio.AddHours(2));
        var conta = await pontos.AbrirAsync(cliente, "Comanda 1", null, inicio.AddDays(10));
        conta.Debitar(60);
        await db.SaveChangesAsync();
        var avisos = new PontosAvisoService(db, pontos, email.Object, push.Object, NullLogger<PontosAvisoService>.Instance);
        var dia = new DateTime(2027, 2, 2, 0, 0, 0, DateTimeKind.Utc);
        await avisos.ExecutarRodadaAsync(dia.AddHours(12));
        Assert.Empty(db.Notifications);
        await avisos.ExecutarRodadaAsync(dia.AddHours(13));
        await avisos.ExecutarRodadaAsync(dia.AddHours(14));
        var n = await db.Notifications.SingleAsync();
        Assert.Contains("60 pts", n.Body);
        Assert.Contains("05/02 às 23:59", n.Body);
        email.Verify(e => e.SendPontosLembreteAsync(cliente.Email!, cliente.Name, n.Title, n.Body), Times.Once);
        push.Verify(p => p.SendAsync(cliente.Id, n.Title, n.Body, "/cliente/perfil?tab=pontos", null), Times.Once);
        await avisos.ExecutarRodadaAsync(dia.AddDays(3).AddHours(13));
        Assert.Equal(2, await db.Notifications.CountAsync());
        await avisos.ExecutarRodadaAsync(dia.AddDays(4).AddHours(3));
        Assert.Equal(0, (await db.Users.SingleAsync()).PointsBalance);
        Assert.Equal(2, await db.Notifications.CountAsync());
    }

    [Fact]
    public async Task VencimentoDeMadrugada_AvisaNaVespera_SemEmailMantemSininho()
    {
        cliente.Email = null;
        await db.SaveChangesAsync();
        await Ganhar(123, inicio);
        var madrugada = inicio.Date.AddDays(30).AddHours(4);
        await db.PontosLotes.ExecuteUpdateAsync(s => s.SetProperty(l => l.VenceEm, madrugada));
        await db.Users.ExecuteUpdateAsync(s => s.SetProperty(u => u.PointsExpiresAt, madrugada));
        db.ChangeTracker.Clear();
        var avisos = new PontosAvisoService(db, pontos, email.Object, push.Object, NullLogger<PontosAvisoService>.Instance);
        await avisos.ExecutarRodadaAsync(inicio.AddDays(29));
        Assert.Contains("01:00", (await db.Notifications.SingleAsync()).Body);
        email.VerifyNoOtherCalls();
    }

    // ── Saldo mudado fora do extrato: ajusta e segue, nunca trava a venda ─────

    private Task MudarPorFora(int saldo, DateTime? prazo) => db.Database.ExecuteSqlInterpolatedAsync(
        $"UPDATE users SET points_balance = {saldo}, points_expires_at = {prazo} WHERE id = {cliente.Id}");

    [Fact]
    public async Task SaldoAumentadoPorFora_ViraAjusteComPrazoNovo()
    {
        await Ganhar(100, inicio);
        await MudarPorFora(130, FimDezembro);
        await Ganhar(5, inicio.AddMonths(1));
        Assert.Equal(135, cliente.PointsBalance);
        var ajuste = await db.PontosMovimentos.SingleAsync(m => m.Tipo == "Ajuste");
        Assert.Equal((30, 130), (ajuste.Quantidade, ajuste.Saldo));
        Assert.Equal(FimJaneiro, ajuste.VenceEm);
        Assert.Equal(135, await db.PontosLotes.SumAsync(l => l.Restante));
    }

    [Fact]
    public async Task SaldoDiminuidoPorFora_TiraPrimeiroDoQueVenceAntes()
    {
        await Ganhar(100, inicio);
        await Ganhar(50, inicio.AddMonths(1));
        await MudarPorFora(20, FimDezembro);
        var conta = await pontos.AbrirAsync(cliente, "Comanda 1", null, inicio.AddMonths(1).AddDays(1));
        conta.Debitar(20);
        await db.SaveChangesAsync();
        Assert.Equal(0, cliente.PointsBalance);
        Assert.Equal(0, await db.PontosLotes.SumAsync(l => l.Restante));
        Assert.Equal(new[] { -100, -30 }, await db.PontosMovimentos.Where(m => m.Tipo == "Ajuste")
            .OrderBy(m => m.Ordem).Select(m => m.Quantidade).ToArrayAsync());
    }

    [Fact]
    public async Task VersaoAntigaNoAr_MantemOPrazoRenovadoQueOClienteViu()
    {
        await Ganhar(100, inicio);
        var renovado = FimDezembro.AddDays(20);
        await MudarPorFora(150, renovado);
        await pontos.AbrirAsync(cliente, "Sistema", null, FimDezembro.AddDays(1));
        await db.SaveChangesAsync();
        Assert.Equal(150, cliente.PointsBalance);
        Assert.Equal(renovado, cliente.PointsExpiresAt);
        Assert.All(await db.PontosLotes.ToListAsync(), l => Assert.Equal(renovado, l.VenceEm));
    }

    // ── Fila por cliente ──────────────────────────────────────────────────────

    [Fact]
    public async Task OperacoesSimultaneas_EsperamAVezEEnxergamOSaldoGravado()
    {
        var arquivo = Path.Combine(Path.GetTempPath(), $"pontos-{Guid.NewGuid():N}.db");
        AppDbContext Abrir() => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={arquivo};Pooling=False").Options);
        var ana = new User { Name = "Ana", PointsBalance = 500, PointsExpiresAt = DateTime.UtcNow.AddDays(9) };
        try
        {
            await using (var inicial = Abrir())
            {
                await inicial.Database.EnsureCreatedAsync();
                inicial.Users.Add(ana);
                await inicial.SaveChangesAsync();
            }
            await Task.WhenAll(Enumerable.Range(0, 8).Select(i => Task.Run(async () =>
            {
                await using var ctx = Abrir();
                using var servico = new PontosService(ctx);
                // Lê o cliente antes da fila, como as telas fazem.
                var u = await ctx.Users.SingleAsync(x => x.Id == ana.Id);
                (await servico.AbrirAsync(u, $"PDV {i}", null)).Creditar(10);
                await ctx.SaveChangesAsync();
            })));
            await using var fim = Abrir();
            Assert.Equal(580, (await fim.Users.SingleAsync(x => x.Id == ana.Id)).PointsBalance);
            Assert.Equal(580, await fim.PontosLotes.SumAsync(l => l.Restante));
            Assert.Equal(9, await fim.PontosMovimentos.CountAsync());
            Assert.Empty(fim.PontosMovimentos.Where(m => m.Tipo == "Ajuste"));
        }
        finally { File.Delete(arquivo); }
    }

    [Fact]
    public async Task ExcluirOperadorComPontos_NaoEsbarraNoExtrato()
    {
        await Ganhar(10, inicio);
        db.ChangeTracker.Clear();
        await db.Users.Where(u => u.Id == cliente.Id).ExecuteDeleteAsync();
        Assert.Empty(db.PontosLotes);
        Assert.Empty(db.PontosMovimentos);
    }
}
