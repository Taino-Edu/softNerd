// =============================================================================
// PdvPixServiceTests.cs — QR Code do Pix no PDV (chave "pdv-pix-qr")
// O QR cobra o que a venda vai gravar; a venda só entra quando o Pix cai, uma vez só.
// InterSyncService mockado — sem HTTP. Venda (Mongo) mockada ou com a conta real do serviço.
// =============================================================================

using CardGameStore.Data;
using CardGameStore.DTOs;
using CardGameStore.Hubs;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Implementations;
using CardGameStore.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using PaymentMethod = CardGameStore.Models.MongoDB.PaymentMethod;

namespace CardGameStore.Tests.Services;

public class PdvPixServiceTests
{
    private static readonly Guid AdminId = Guid.NewGuid();

    private static AppDbContext CreateDb()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        db.IntegrationConfigs.Add(new IntegrationConfig { Source = "inter" });
        db.SaveChanges();
        return db;
    }

    private static Mock<InterSyncService> InterMock(string status = "ATIVA")
    {
        var env = new Mock<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
        env.Setup(e => e.EnvironmentName).Returns("Development");
        var config = new ConfigurationBuilder().Build();
        var inter = new Mock<InterSyncService>(
            new Mock<IServiceScopeFactory>().Object, new EncryptionService(config, env.Object),
            config, NullLogger<InterSyncService>.Instance);
        inter.Setup(i => i.CriarCobrancaAsync(It.IsAny<IntegrationConfig>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string>()))
            .ReturnsAsync((IntegrationConfig _, int _, string? _, string? _, string _) => new PixCobrancaResult
            {
                TxId = Guid.NewGuid().ToString("N"), Status = "ATIVA", PixCopiaCola = "000201...", ImagemQrCode = "data:image/png;base64,AA",
                ExpiraEm = DateTime.UtcNow.AddHours(1),
            });
        inter.Setup(i => i.ConsultarCobrancaAsync(It.IsAny<IntegrationConfig>(), It.IsAny<string>()))
            .ReturnsAsync(new PixCobrancaResult { Status = status });
        inter.Setup(i => i.RemoverCobrancaAsync(It.IsAny<IntegrationConfig>(), It.IsAny<string>()))
            .ReturnsAsync(new PixCobrancaResult { Status = "REMOVIDA_PELO_USUARIO_RECEBEDOR" });
        return inter;
    }

    /// <summary>Venda (Mongo) de mentira: guarda o que foi registrado e acha pelo txid.</summary>
    private static (Mock<IVendaAvulsaService> Mock, List<VendaAvulsaRequest> Registradas) Vendas(
        VendaAvulsaTotais? totais = null, Exception? falha = null)
    {
        var registradas = new List<VendaAvulsaRequest>();
        var gravadas = new Dictionary<string, VendaAvulsaDto>();
        var mock = new Mock<IVendaAvulsaService>();
        if (totais is not null)
            mock.Setup(v => v.CalcularAsync(It.IsAny<VendaAvulsaRequest>())).ReturnsAsync(totais);
        var registrar = mock.Setup(v => v.RegisterAsync(It.IsAny<VendaAvulsaRequest>(), It.IsAny<Guid>(), It.IsAny<string>()));
        if (falha is not null) registrar.ThrowsAsync(falha);
        else registrar.ReturnsAsync((VendaAvulsaRequest r, Guid _, string _) =>
        {
            registradas.Add(r);
            var dto = new VendaAvulsaDto { Id = $"venda-{registradas.Count}", PaymentMethod = r.PaymentMethod, TotalInReais = 50m };
            gravadas[r.PixTxId!] = dto;
            return dto;
        });
        mock.Setup(v => v.BuscarVendaDoPixAsync(It.IsAny<string>()))
            .ReturnsAsync((string tx) => gravadas.GetValueOrDefault(tx));
        return (mock, registradas);
    }

    private static VendaAvulsaRequest Venda(string forma = "Pix", string? segunda = null, int segundoValor = 0) => new()
    {
        ClientName = "Maria", PaymentMethod = forma, SecondPaymentMethod = segunda, SecondPaymentAmountInCents = segundoValor,
        Items = [new VendaAvulsaItemRequest { ProductId = Guid.NewGuid(), Quantity = 1 }],
    };

    private static (PdvPixService Pdv, PixReconciliationService Conciliacao) Servicos(
        AppDbContext db, InterSyncService inter, IVendaAvulsaService vendas)
    {
        var vendaDoPix = new PdvPixVendaService(db, vendas, NullLogger<PdvPixVendaService>.Instance);
        var conciliacao = new PixReconciliationService(db, inter, new Mock<IComandaService>().Object,
            new Mock<IEmailService>().Object, new Mock<IPushService>().Object,
            NullLogger<PixReconciliationService>.Instance, pdvPixVenda: vendaDoPix);
        return (new PdvPixService(db, inter, vendas, conciliacao, vendaDoPix, NullLogger<PdvPixService>.Instance), conciliacao);
    }

    // ── Gerar: o QR cobra o valor certo e não grava venda ─────────────────────

    [Fact]
    public async Task Gerar_PixInteiro_CobraOTotalComDescontoESoGuardaAVenda()
    {
        var db = CreateDb();
        var inter = InterMock();
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 500, 10, 4500, PaymentMethod.Pix, 4500, null, 0));
        var (pdv, _) = Servicos(db, inter.Object, vendas.Object);

        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        qr.ValorEmReais.Should().Be(45.00m);
        inter.Verify(i => i.CriarCobrancaAsync(It.IsAny<IntegrationConfig>(), 4500, "Maria", null, It.IsAny<string>()), Times.Once);
        registradas.Should().BeEmpty("a venda só entra quando o Pix cai");
        var pix = await db.PixCobrancas.SingleAsync();
        pix.Origem.Should().Be(PixCobrancaOrigem.VendaAvulsa);
        pix.VendaAvulsaPedidoJson.Should().Contain("Maria");
        pix.VendaAvulsaId.Should().BeNull();
    }

    [Fact]
    public async Task Gerar_PagamentoDividido_CobraSoAParteDoPix()
    {
        var db = CreateDb();
        var inter = InterMock();
        // R$ 50: R$ 30 em dinheiro (principal) e R$ 20 no Pix (segunda forma)
        var (vendas, _) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Dinheiro, 3000, PaymentMethod.Pix, 2000));
        var (pdv, _) = Servicos(db, inter.Object, vendas.Object);

        var qr = await pdv.GerarAsync(Venda("Dinheiro", "Pix", 2000), AdminId, "Caixa");

        qr.ValorEmReais.Should().Be(20.00m);
    }

    [Fact]
    public async Task Gerar_VendaSemPix_Recusa()
    {
        var db = CreateDb();
        var (vendas, _) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Dinheiro, 5000, null, 0));
        var (pdv, _) = Servicos(db, InterMock().Object, vendas.Object);

        var acao = () => pdv.GerarAsync(Venda("Dinheiro"), AdminId, "Caixa");

        (await acao.Should().ThrowAsync<PdvPixException>()).Which.StatusCode.Should().Be(400);
        (await db.PixCobrancas.CountAsync()).Should().Be(0);
    }

    // ── Pagamento: a venda entra uma vez só ───────────────────────────────────

    [Fact]
    public async Task Status_PixPago_RegistraAVendaUmaVezComOTxid()
    {
        var db = CreateDb();
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0));
        var (pdv, conciliacao) = Servicos(db, InterMock("CONCLUIDA").Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        var status = await pdv.StatusAsync(qr.TxId, AdminId);
        // Robô e "verificar" de novo depois: nada de venda em dobro
        var pix = await db.PixCobrancas.SingleAsync();
        await conciliacao.ReconciliarAsync(pix);
        var deNovo = await pdv.StatusAsync(qr.TxId, AdminId);

        status.Status.Should().Be("CONCLUIDA");
        status.Venda!.Id.Should().Be("venda-1");
        deNovo.Venda!.Id.Should().Be("venda-1");
        registradas.Should().ContainSingle();
        registradas[0].PixTxId.Should().Be(qr.TxId);
        registradas[0].ClientName.Should().Be("Maria");
        vendas.Verify(v => v.RegisterAsync(It.IsAny<VendaAvulsaRequest>(), AdminId, "Caixa"), Times.Once);
        db.ChangeTracker.Clear();
        (await db.PixCobrancas.SingleAsync()).VendaAvulsaId.Should().Be("venda-1");
    }

    [Fact]
    public async Task Robo_PixPagoComATelaFechada_RegistraAVenda()
    {
        var db = CreateDb();
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0));
        var (pdv, _) = Servicos(db, InterMock().Object, vendas.Object);
        await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        // O robô roda depois, com o Inter dizendo que pagou
        var (_, roboConcilia) = Servicos(db, InterMock("CONCLUIDA").Object, vendas.Object);
        await roboConcilia.ReconciliarAsync(await db.PixCobrancas.SingleAsync());

        registradas.Should().ContainSingle();
    }

    [Fact]
    public async Task Status_PixAindaNaoPago_NaoRegistra()
    {
        var db = CreateDb();
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0));
        var (pdv, _) = Servicos(db, InterMock("ATIVA").Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        var status = await pdv.StatusAsync(qr.TxId, AdminId);

        status.Status.Should().Be("ATIVA");
        status.Venda.Should().BeNull();
        registradas.Should().BeEmpty();
    }

    [Fact]
    public async Task Status_VendaFalhaDepoisDoPix_LiberaEMostraOMotivo()
    {
        var db = CreateDb();
        var (vendas, _) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0),
            falha: new InvalidOperationException("Estoque insuficiente para 'Booster'."));
        var (pdv, _) = Servicos(db, InterMock("CONCLUIDA").Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        var status = await pdv.StatusAsync(qr.TxId, AdminId);

        status.Venda.Should().BeNull();
        status.Erro.Should().Contain("Estoque insuficiente");
        db.ChangeTracker.Clear();
        (await db.PixCobrancas.SingleAsync()).VendaAvulsaId.Should().BeNull("o claim volta pra poder tentar de novo");
    }

    // ── Cancelar ao fechar o QR ───────────────────────────────────────────────

    [Fact]
    public async Task Cancelar_NaoPago_DerrubaNoBancoSemVenda()
    {
        var db = CreateDb();
        var inter = InterMock("ATIVA");
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0));
        var (pdv, _) = Servicos(db, inter.Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        var status = await pdv.CancelarAsync(qr.TxId, AdminId);

        status.Status.Should().Be("REMOVIDA_PELO_USUARIO_RECEBEDOR");
        inter.Verify(i => i.RemoverCobrancaAsync(It.IsAny<IntegrationConfig>(), qr.TxId), Times.Once);
        registradas.Should().BeEmpty();
    }

    [Fact]
    public async Task Cancelar_PagoNoMeioTempo_NaoDerrubaERegistraAVenda()
    {
        var db = CreateDb();
        var inter = InterMock("CONCLUIDA");
        var (vendas, registradas) = Vendas(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 5000, null, 0));
        var (pdv, _) = Servicos(db, inter.Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda(), AdminId, "Caixa");

        var status = await pdv.CancelarAsync(qr.TxId, AdminId);

        status.Venda.Should().NotBeNull();
        registradas.Should().ContainSingle();
        inter.Verify(i => i.RemoverCobrancaAsync(It.IsAny<IntegrationConfig>(), It.IsAny<string>()), Times.Never);
    }

    // ── A conta do QR é a mesma da venda (serviço real) ───────────────────────

    [Fact]
    public async Task Calcular_UsaPromocaoDescontoEDivisaoComoOResgistro()
    {
        var db = CreateDb();
        var produto = new Product
        {
            Id = Guid.NewGuid(), Name = "Booster", Category = "MTG", PriceInCents = 3000,
            DiscountPriceInCents = 2500, StockQuantity = 5, IsActive = true,
        };
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var service = new VendaAvulsaService(db, new Mock<IMongoDatabase>().Object, NullLogger<VendaAvulsaService>.Instance,
            new Mock<IServiceScopeFactory>().Object, new Mock<IHubContext<ComandaHub>>().Object);

        var totais = await service.CalcularAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Dinheiro", SecondPaymentMethod = "Pix", SecondPaymentAmountInCents = 2000,
            DiscountInCents = 500,
            Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 2 }],
        });

        totais.SubtotalEmCentavos.Should().Be(5000);   // 2 × R$ 25 (promoção)
        totais.TotalEmCentavos.Should().Be(4500);      // − R$ 5 de desconto
        totais.PrimeiroValorEmCentavos.Should().Be(2500);
        totais.ValorNoPix.Should().Be(2000);
        db.ChangeTracker.Clear();
        (await db.Products.FindAsync(produto.Id))!.StockQuantity.Should().Be(5, "calcular não baixa estoque");
    }

    [Fact]
    public async Task Calcular_SemEstoque_RecusaAntesDeGerarOQr()
    {
        var db = CreateDb();
        var produto = new Product { Id = Guid.NewGuid(), Name = "Booster", Category = "MTG", PriceInCents = 3000, StockQuantity = 1, IsActive = true };
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var service = new VendaAvulsaService(db, new Mock<IMongoDatabase>().Object, NullLogger<VendaAvulsaService>.Instance,
            new Mock<IServiceScopeFactory>().Object, new Mock<IHubContext<ComandaHub>>().Object);

        var acao = () => service.CalcularAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Pix", Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 2 }],
        });

        await acao.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Estoque insuficiente*");
    }

    // ── Revisão do Codex no PR #203 ───────────────────────────────────────────

    [Fact]
    public async Task Status_VendaEntrouMasOResteDoPagamentoFalhou_MostraPendenciaENaoSucesso()
    {
        var db = CreateDb();
        var vendaGravada = new VendaAvulsaDto { Id = "venda-1", ClientName = "Maria", PaymentMethod = PaymentMethod.Pix };
        var vendas = new Mock<IVendaAvulsaService>();
        vendas.Setup(v => v.CalcularAsync(It.IsAny<VendaAvulsaRequest>()))
            .ReturnsAsync(new VendaAvulsaTotais(5000, 0, 0, 5000, PaymentMethod.Pix, 3000, PaymentMethod.Cashback, 2000));
        // A venda entra no Mongo e o cashback falha depois (saldo gasto entre o QR e o pagamento)
        vendas.Setup(v => v.RegisterAsync(It.IsAny<VendaAvulsaRequest>(), It.IsAny<Guid>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("Saldo cashback insuficiente para o segundo pagamento."));
        vendas.Setup(v => v.BuscarVendaDoPixAsync(It.IsAny<string>())).ReturnsAsync(vendaGravada);
        var (pdv, _) = Servicos(db, InterMock("CONCLUIDA").Object, vendas.Object);
        var qr = await pdv.GerarAsync(Venda("Pix", "Cashback", 2000), AdminId, "Caixa");

        var status = await pdv.StatusAsync(qr.TxId, AdminId);

        status.Venda!.Id.Should().Be("venda-1");
        status.Erro.Should().Contain("Saldo cashback insuficiente", "a venda entrou incompleta: não é sucesso");
        db.ChangeTracker.Clear();
        (await db.PixCobrancas.SingleAsync()).VendaAvulsaId.Should().Be("venda-1", "a venda existe: ninguém registra outra");
        vendas.Verify(v => v.RegisterAsync(It.IsAny<VendaAvulsaRequest>(), It.IsAny<Guid>(), It.IsAny<string>()), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Pontos_PagamentoDividido_NaoDebitaSeVencidoOuMongoFalha(bool vencido)
    {
        using var db = CreateDb();
        var cliente = new User { Name = "Cliente", PointsBalance = 3000,
            PointsExpiresAt = DateTime.UtcNow.AddDays(vencido ? -1 : 1) };
        var produto = new Product { Name = "Booster", Category = "MTG", PriceInCents = 3000, StockQuantity = 5, IsActive = true };
        db.Users.Add(cliente);
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var colecao = new Mock<IMongoCollection<CardGameStore.Models.MongoDB.VendaAvulsa>>();
        colecao.Setup(c => c.InsertOneAsync(It.IsAny<CardGameStore.Models.MongoDB.VendaAvulsa>(), It.IsAny<InsertOneOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TimeoutException("Mongo fora"));
        var mongo = new Mock<IMongoDatabase>();
        mongo.Setup(m => m.GetCollection<CardGameStore.Models.MongoDB.VendaAvulsa>(It.IsAny<string>(), It.IsAny<MongoCollectionSettings>()))
            .Returns(colecao.Object);
        var service = new VendaAvulsaService(db, mongo.Object, NullLogger<VendaAvulsaService>.Instance,
            Mock.Of<IServiceScopeFactory>(), Mock.Of<IHubContext<ComandaHub>>());
        var acao = () => service.RegisterAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Pix", UserId = cliente.Id, SecondPaymentMethod = "Pontos", SecondPaymentAmountInCents = 2000,
            Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 1 }]
        }, AdminId, "Caixa");
        if (vencido)
        {
            await acao.Should().ThrowAsync<InvalidOperationException>().WithMessage("*expirados*");
            colecao.VerifyNoOtherCalls();
        }
        else await acao.Should().ThrowAsync<TimeoutException>();
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        Assert.Equal(3000, (await db.Users.SingleAsync()).PointsBalance);
        Assert.Equal(5, (await db.Products.SingleAsync()).StockQuantity);
        Assert.Empty(db.PontosMovimentos);
    }

    [Theory]
    [InlineData(null, 0, 50, false)]
    [InlineData("Pontos", 2000, 30, false)]
    [InlineData("Cashback", 2000, 0, false)]
    [InlineData(null, 0, 50, true)]   // pedido do site: homologar/pagar já abre a transação
    public async Task Pontos_VendaDividida_GanhaComoNaComanda(string? segunda, int valor, int ganhos, bool naTransacaoDoPedido)
    {
        using var db = CreateDb();
        var cliente = new User { Name = "Cliente", PointsBalance = 3000, BalanceInCents = 3000, PointsExpiresAt = DateTime.UtcNow.AddDays(9) };
        var produto = new Product { Name = "Booster", Category = "MTG", PriceInCents = 5000, StockQuantity = 5, IsActive = true };
        db.Users.Add(cliente);
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var mongo = new Mock<IMongoDatabase>();
        mongo.Setup(m => m.GetCollection<CardGameStore.Models.MongoDB.VendaAvulsa>(It.IsAny<string>(), It.IsAny<MongoCollectionSettings>()))
            .Returns(Mock.Of<IMongoCollection<CardGameStore.Models.MongoDB.VendaAvulsa>>());
        var hub = new Mock<IHubContext<ComandaHub>> { DefaultValue = DefaultValue.Mock };
        var service = new VendaAvulsaService(db, mongo.Object, NullLogger<VendaAvulsaService>.Instance,
            Mock.Of<IServiceScopeFactory>(), hub.Object);
        await using var tx = naTransacaoDoPedido ? await db.Database.BeginTransactionAsync() : null;

        await service.RegisterAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Dinheiro", UserId = cliente.Id, SecondPaymentMethod = segunda, SecondPaymentAmountInCents = valor,
            Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 1 }]
        }, AdminId, "Caixa");

        if (tx != null) await tx.CommitAsync();
        Assert.Equal(ganhos, await db.PontosMovimentos.Where(m => m.Tipo == "Ganho").SumAsync(m => m.Quantidade));
    }

    [Theory]
    [InlineData("Cashback", 0)]     // não rendeu nada: não mexe nos pontos de outras compras
    [InlineData("Pix", 50)]
    public async Task PontosGanhos_EstornoUsaAMesmaRegraDoRegistro(string segunda, int tirados)
    {
        Assert.Equal(tirados, VendaAvulsaService.PontosGanhos("Dinheiro", segunda, 5000, 3000));
    }

    [Fact]
    public async Task Registrar_MongoFalha_DevolveOEstoqueBaixado()
    {
        var db = CreateDb();
        var produto = new Product { Id = Guid.NewGuid(), Name = "Booster", Category = "MTG", PriceInCents = 3000, StockQuantity = 5, IsActive = true };
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var colecao = new Mock<IMongoCollection<CardGameStore.Models.MongoDB.VendaAvulsa>>();
        colecao.Setup(c => c.InsertOneAsync(It.IsAny<CardGameStore.Models.MongoDB.VendaAvulsa>(), It.IsAny<InsertOneOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TimeoutException("Mongo fora"));
        var mongo = new Mock<IMongoDatabase>();
        mongo.Setup(m => m.GetCollection<CardGameStore.Models.MongoDB.VendaAvulsa>(It.IsAny<string>(), It.IsAny<MongoCollectionSettings>()))
            .Returns(colecao.Object);
        var service = new VendaAvulsaService(db, mongo.Object, NullLogger<VendaAvulsaService>.Instance,
            new Mock<IServiceScopeFactory>().Object, new Mock<IHubContext<ComandaHub>>().Object);

        var acao = () => service.RegisterAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Pix", Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 2 }],
        }, AdminId, "Caixa");

        await acao.Should().ThrowAsync<TimeoutException>();
        db.ChangeTracker.Clear();
        (await db.Products.FindAsync(produto.Id))!.StockQuantity.Should().Be(5, "a venda não entrou: o estoque volta");
    }

    [Fact]
    public async Task Registrar_SegundoPagamentoInvalido_NaoMexeNoEstoque()
    {
        var db = CreateDb();
        var produto = new Product { Id = Guid.NewGuid(), Name = "Booster", Category = "MTG", PriceInCents = 3000, StockQuantity = 5, IsActive = true };
        db.Products.Add(produto);
        await db.SaveChangesAsync();
        var service = new VendaAvulsaService(db, new Mock<IMongoDatabase>().Object, NullLogger<VendaAvulsaService>.Instance,
            new Mock<IServiceScopeFactory>().Object, new Mock<IHubContext<ComandaHub>>().Object);

        var acao = () => service.RegisterAsync(new VendaAvulsaRequest
        {
            PaymentMethod = "Pix", SecondPaymentMethod = "Dinheiro", SecondPaymentAmountInCents = 9000, // maior que o total
            Items = [new VendaAvulsaItemRequest { ProductId = produto.Id, Quantity = 1 }],
        }, AdminId, "Caixa");

        await acao.Should().ThrowAsync<InvalidOperationException>();
        db.ChangeTracker.Clear();
        (await db.Products.FindAsync(produto.Id))!.StockQuantity.Should().Be(5);
    }
}
