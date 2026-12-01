// =============================================================================
// LigaMensalServiceTests.cs — ranking da Liga Mensal (Services/Liga/LigaMensalService.cs)
// =============================================================================

using CardGameStore.Data;
using CardGameStore.DTOs;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Implementations;
using CardGameStore.Services.Liga;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Tests.Services;

public class LigaMensalServiceTests
{
    private static readonly Guid AdminId = Guid.NewGuid();

    private sealed class Ambiente
    {
        public required AppDbContext Db { get; init; }
        public required LigaMensalService Liga { get; init; }

        public User Jogador(string nome)
        {
            var u = new User { Name = nome, Email = $"{Guid.NewGuid():N}@test.com", PasswordHash = "h", Role = UserRole.Customer };
            Db.Users.Add(u);
            Db.SaveChanges();
            return u;
        }

        /// <param name="inicioUtc">Começo do campeonato, em UTC (como fica no banco).</param>
        public Championship Campeonato(DateTime inicioUtc, ChampionshipStatus status = ChampionshipStatus.Finalizado,
                                       params (User Jogador, int Colocacao, string? Deck)[] resultado)
        {
            var ch = new Championship { Name = "Semanal", Game = "Pokemon", StartDate = inicioUtc, Status = status };
            Db.Championships.Add(ch);
            var numero = 1;
            foreach (var (jogador, colocacao, deck) in resultado)
                Db.ChampionshipParticipants.Add(new ChampionshipParticipant
                {
                    ChampionshipId = ch.Id, UserId = jogador.Id, PlayerNumber = numero++,
                    Placement = colocacao, DeckName = deck,
                });
            Db.SaveChanges();
            return ch;
        }

        public void Manual(int ano, int mes, string nome, int pontos, string? decks = null)
        {
            Db.LigaMensalManualEntries.Add(new LigaMensalManualEntry
            {
                Ano = ano, Mes = mes, PlayerName = nome, TotalPoints = pontos, Decks = decks, CreatedByAdminId = AdminId,
            });
            Db.SaveChanges();
        }
    }

    private static Ambiente Criar()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();

        return new Ambiente { Db = db, Liga = new LigaMensalService(db) };
    }

    /// <summary>Instante em Brasília (UTC−3, sem horário de verão desde 2019) → UTC.</summary>
    private static DateTime Br(int ano, int mes, int dia, int hora = 19) =>
        new DateTime(ano, mes, dia, hora, 0, 0, DateTimeKind.Utc).AddHours(3);

    // -------------------------------------------------------------------------
    // Pontuação
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 7)]
    [InlineData(3, 5)]
    [InlineData(4, 3)]
    [InlineData(5, 1)]
    [InlineData(32, 1)]
    public void PontosPorColocacao_SegueATabelaDaLoja(int colocacao, int pontos) =>
        LigaMensalService.PontosPorColocacao(colocacao).Should().Be(pontos);

    [Fact]
    public async Task Ranking_LevaOPokemonPreferido()
    {
        // Foto do jogador no ranking da Liga (chave pokemon-preferido)
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        ana.PokemonFavorito = "eevee"; ana.PokemonFavoritoShiny = true; amb.Db.SaveChanges();
        var beto = amb.Jogador("Beto");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(ana, 1, "Charizard"), (beto, 2, "Gardevoir")]);

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Single(l => l.PlayerName == "Ana").Should().Match<LigaMensalRankingDto>(l => l.Pokemon == "eevee" && l.Shiny);
        r.Ranking.Single(l => l.PlayerName == "Beto").Pokemon.Should().BeNull("sem Pokémon, a foto sai do deck");
    }

    [Fact]
    public async Task Ranking_SomaOsCampeonatosDoMes_EOrdenaPorPontos()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        var beto = amb.Jogador("Beto");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(ana, 1, "Charizard"), (beto, 2, "Gardevoir")]);
        amb.Campeonato(Br(2026, 10, 10), resultado: [(beto, 1, "Gardevoir"), (ana, 3, "Lugia")]);

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.MesLabel.Should().Be("Outubro de 2026");
        r.Ranking.Select(l => (l.PlayerName, l.TotalPoints, l.EventsPlayed, l.BestPlacement)).Should().Equal(
            ("Beto", 17, 2, 1),
            ("Ana", 15, 2, 1));
        r.Ranking[1].Decks.Should().Equal("Charizard", "Lugia");
    }

    [Fact]
    public async Task Ranking_CampeonatoAvulso_NaoSomaNaLiga()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        var beto = amb.Jogador("Beto");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(ana, 1, null), (beto, 2, null)]);
        var avulso = amb.Campeonato(Br(2026, 10, 10), resultado: [(beto, 1, null), (ana, 2, null)]);
        avulso.Modalidade = ModalidadeTorneio.Campeonato;
        amb.Db.SaveChanges();

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Select(l => (l.PlayerName, l.TotalPoints, l.EventsPlayed)).Should().Equal(("Ana", 10, 1), ("Beto", 7, 1));
    }

    [Fact]
    public async Task Meses_SoCampeonatoAvulso_NaoViraMesDaLiga()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        var avulso = amb.Campeonato(Br(2026, 9, 10), resultado: [(ana, 1, null)]);
        avulso.Modalidade = ModalidadeTorneio.Campeonato;
        amb.Db.SaveChanges();

        (await amb.Liga.MesesComDadosAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Ranking_UsaOMesDeBrasilia_NaoODoServidor()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        // 31/10 às 22h em Brasília já é 01/11 em UTC — tem que contar em outubro
        amb.Campeonato(Br(2026, 10, 31, hora: 22), resultado: [(ana, 1, null)]);
        // 01/11 às 00h30 em Brasília — novembro, já com o ponto de participação pra todos (2º = 7 + 1)
        amb.Campeonato(Br(2026, 11, 1, hora: 0).AddMinutes(30), resultado: [(ana, 2, null)]);

        (await amb.Liga.RankingAsync(2026, 10)).Ranking.Single().TotalPoints.Should().Be(10);
        (await amb.Liga.RankingAsync(2026, 11)).Ranking.Single().TotalPoints.Should().Be(8);
    }

    [Fact]
    public async Task Ranking_EmpateDePontos_DesempataPorEventosEDepoisNome()
    {
        var amb = Criar();
        var carla = amb.Jogador("Carla");
        var bia = amb.Jogador("Bia");
        var davi = amb.Jogador("Davi");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(davi, 2, null), (carla, 1, null)]);  // Davi 7, Carla 10
        amb.Campeonato(Br(2026, 10, 10), resultado: [(bia, 1, null)]);                    // Bia 10
        amb.Campeonato(Br(2026, 10, 17), resultado: [(davi, 4, null)]);                   // Davi 10, 2 eventos

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Select(l => l.PlayerName).Should().Equal("Davi", "Bia", "Carla");
        // Davi jogou mais etapas; Bia e Carla empatam em pontos, etapas e vitórias: dividem a posição
        r.Ranking.Select(l => l.Position).Should().Equal(1, 2, 2);
    }

    // -------------------------------------------------------------------------
    // Ponto de participação pra todos (chave liga-ponto-participacao, desde nov/2026)
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1, 11)]
    [InlineData(2, 8)]
    [InlineData(3, 6)]
    [InlineData(4, 4)]
    [InlineData(5, 1)]
    [InlineData(32, 1)]
    public void ComParticipacao_TopQuatroGanhaMaisUm(int colocacao, int pontos) =>
        RegraDePontosLiga.ComParticipacao(colocacao).Should().Be(pontos);

    [Fact]
    public async Task Novembro_CasoDoMaikon_EmpateEm27_CabralNaFrentePorVencerMaisEtapas()
    {
        // Novembro/2026 de verdade: Samuel 1º, 3º, 3º, 4º (23 na regra antiga) e Lucas Cabral 1º, 1º, 4º e
        // um 6º (24). Com o ponto de participação pra todos, os dois vão a 27 e jogaram as 4 etapas;
        // o Cabral venceu 2 e o Samuel 1 — o Cabral fica em 1º.
        var amb = Criar();
        var samuel = amb.Jogador("SAMUEL DA CRUZ CARDOSO");
        var lucas = amb.Jogador("Lucas Cabral");
        amb.Campeonato(Br(2026, 11, 3), resultado: [(samuel, 1, null), (lucas, 4, null)]);
        amb.Campeonato(Br(2026, 11, 10), resultado: [(lucas, 1, null), (samuel, 3, null)]);
        amb.Campeonato(Br(2026, 11, 17), resultado: [(lucas, 1, null), (samuel, 3, null)]);
        amb.Campeonato(Br(2026, 11, 24), resultado: [(samuel, 4, null), (lucas, 6, null)]);

        var r = await amb.Liga.RankingAsync(2026, 11);

        r.Ranking.Select(l => (l.PlayerName, l.TotalPoints, l.Position)).Should().Equal(
            ("Lucas Cabral", 27, 1), ("SAMUEL DA CRUZ CARDOSO", 27, 2));
    }

    [Fact]
    public async Task Desempate_MaisEtapasJogadasVemAntesDeMaisVitorias()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        var beto = amb.Jogador("Beto");
        // Ana: 1º (11) + 1º (11) = 22 em 2 etapas. Beto: 1º (11) + 3º (6) + 4º (4) + 6º (1) = 22 em 4 etapas.
        amb.Campeonato(Br(2026, 11, 3), resultado: [(ana, 1, null), (beto, 6, null)]);
        amb.Campeonato(Br(2026, 11, 10), resultado: [(ana, 1, null), (beto, 3, null)]);
        amb.Campeonato(Br(2026, 11, 17), resultado: [(beto, 1, null)]);
        amb.Campeonato(Br(2026, 11, 24), resultado: [(beto, 4, null)]);

        var r = await amb.Liga.RankingAsync(2026, 11);

        r.Ranking.Select(l => (l.PlayerName, l.TotalPoints, l.Position)).Should().Equal(
            ("Beto", 22, 1), ("Ana", 22, 2));
    }

    [Fact]
    public async Task ChaveDesligada_VoltaARegraAntiga()
    {
        var amb = Criar();
        amb.Db.FuncionalidadesEstado.Add(new FuncionalidadeEstado
        {
            Codigo = CardGameStore.Configuration.Funcionalidades.LigaPontoParticipacao, Ligada = false,
        });
        amb.Db.SaveChanges();
        var ana = amb.Jogador("Ana");
        amb.Campeonato(Br(2026, 11, 3), resultado: [(ana, 1, null)]);

        (await amb.Liga.RankingAsync(2026, 11)).Ranking.Single().TotalPoints.Should().Be(10);
    }

    [Fact]
    public async Task MesesAntesDeNovembro_FicamComoForamPremiados()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        amb.Campeonato(Br(2026, 10, 24), resultado: [(ana, 1, null)]);

        (await amb.Liga.RankingAsync(2026, 10)).Ranking.Single().TotalPoints.Should().Be(10);
    }

    // -------------------------------------------------------------------------
    // O que mudou na v1.41.0 (chave ligada)
    // -------------------------------------------------------------------------

    [Fact]
    public async Task Ranking_DoisJogadoresComOMesmoNome_CadaUmComOsSeusPontos()
    {
        var amb = Criar();
        var joao1 = amb.Jogador("João Silva");
        var joao2 = amb.Jogador("João Silva");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(joao1, 1, null), (joao2, 2, null)]);

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Should().HaveCount(2);
        r.Ranking.Select(l => l.UserId).Should().BeEquivalentTo([joao1.Id, joao2.Id]);
        r.Ranking.Sum(l => l.TotalPoints).Should().Be(17);
    }

    [Fact]
    public async Task Ranking_CampeonatoCancelado_NaoSoma()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(ana, 1, null)]);
        amb.Campeonato(Br(2026, 10, 10), ChampionshipStatus.Cancelado, (ana, 1, null));

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Single().Should().Match<LigaMensalRankingDto>(l => l.TotalPoints == 10 && l.EventsPlayed == 1);
    }

    [Fact]
    public async Task Decks_DoMaisJogadoProMenos_PraPaginaMostrarODeckPrincipal()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        amb.Campeonato(Br(2026, 10, 3),  resultado: [(ana, 2, "Lugia")]);
        amb.Campeonato(Br(2026, 10, 10), resultado: [(ana, 1, "Dragapult ex")]);
        amb.Campeonato(Br(2026, 10, 17), resultado: [(ana, 1, "dragapult EX")]);

        var linha = (await amb.Liga.RankingAsync(2026, 10)).Ranking.Single();

        linha.Decks.Should().Equal("Dragapult ex", "Lugia"); // 2 vezes antes de 1, sem duplicar por maiúscula
    }

    [Fact]
    public async Task Manual_EntraNaLinhaDoJogadorComOMesmoNome_IgnorandoMaiusculasEEspacos()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana Souza");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(ana, 1, "Charizard")]);
        amb.Manual(2026, 10, "  ana   SOUZA ", 5, "Lugia, Charizard");

        var linha = (await amb.Liga.RankingAsync(2026, 10)).Ranking.Single();

        linha.UserId.Should().Be(ana.Id);
        linha.TotalPoints.Should().Be(15);
        linha.Decks.Should().Equal("Charizard", "Lugia");
    }

    [Fact]
    public async Task Manual_SemJogadorNoSistema_ViraLinhaPropria_EOsDoMesmoNomeSomam()
    {
        var amb = Criar();
        amb.Manual(2026, 10, "Cabral", 10);
        amb.Manual(2026, 10, "cabral", 7);

        var linha = (await amb.Liga.RankingAsync(2026, 10)).Ranking.Single();

        linha.Should().Match<LigaMensalRankingDto>(l =>
            l.PlayerName == "Cabral" && l.TotalPoints == 17 && l.EventsPlayed == 0 && l.BestPlacement == 0);
    }

    [Fact]
    public async Task Manual_ComHomonimosNoSistema_NaoChutaDeQuemE()
    {
        var amb = Criar();
        var joao1 = amb.Jogador("João");
        var joao2 = amb.Jogador("João");
        amb.Campeonato(Br(2026, 10, 3), resultado: [(joao1, 1, null), (joao2, 2, null)]);
        amb.Manual(2026, 10, "João", 3);

        var r = await amb.Liga.RankingAsync(2026, 10);

        r.Ranking.Should().HaveCount(3);
        r.Ranking.Single(l => l.UserId == joao1.Id).TotalPoints.Should().Be(10);
        r.Ranking.Single(l => l.UserId == joao2.Id).TotalPoints.Should().Be(7);
    }

    [Fact]
    public async Task Manual_DeOutroMes_NaoEntra()
    {
        var amb = Criar();
        amb.Manual(2026, 9, "Cabral", 10);

        (await amb.Liga.RankingAsync(2026, 10)).Ranking.Should().BeEmpty();
    }

    // -------------------------------------------------------------------------
    // Fallback (chave desligada) — tem que ser o cálculo de antes, defeitos inclusos
    // -------------------------------------------------------------------------

    // -------------------------------------------------------------------------
    // Validação, meses e lançamentos manuais
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    [InlineData(0, 10)]
    [InlineData(99999, 10)]
    public async Task Ranking_MesOuAnoInvalido_Recusa400(int ano, int mes)
    {
        var amb = Criar();

        var acao = () => amb.Liga.RankingAsync(ano, mes);

        (await acao.Should().ThrowAsync<LigaMensalException>()).Which.Status.Should().Be(400);
    }

    [Fact]
    public async Task Meses_ListaOsQueTemDados_DoMaisNovo_NoMesDeBrasilia()
    {
        var amb = Criar();
        var ana = amb.Jogador("Ana");
        amb.Campeonato(Br(2026, 8, 31, hora: 22), resultado: [(ana, 1, null)]); // agosto em Brasília
        amb.Manual(2026, 10, "Cabral", 5);
        amb.Manual(2026, 10, "Bia", 5);

        var meses = await amb.Liga.MesesComDadosAsync();

        meses.Select(m => m.MesLabel).Should().Equal("Outubro de 2026", "Agosto de 2026");
    }

    [Fact]
    public async Task Manual_CriarEditarRemover()
    {
        var amb = Criar();
        var req = new SaveLigaMensalManualEntryRequest { Ano = 2026, Mes = 10, PlayerName = "  Cabral ", TotalPoints = 5, Decks = " " };

        var criado = await amb.Liga.CriarManualAsync(req, AdminId);
        criado.PlayerName.Should().Be("Cabral");
        criado.Decks.Should().BeNull();

        var editado = await amb.Liga.EditarManualAsync(criado.Id,
            new SaveLigaMensalManualEntryRequest { Ano = 2026, Mes = 10, PlayerName = "Cabral", TotalPoints = 8 });
        editado.TotalPoints.Should().Be(8);

        await amb.Liga.RemoverManualAsync(criado.Id);
        (await amb.Liga.ListarManuaisAsync(2026, 10)).Should().BeEmpty();
    }

    [Fact]
    public async Task Manual_EditarOuRemoverInexistente_404()
    {
        var amb = Criar();
        var req = new SaveLigaMensalManualEntryRequest { Ano = 2026, Mes = 10, PlayerName = "X" };

        (await FluentActions.Awaiting(() => amb.Liga.EditarManualAsync(Guid.NewGuid(), req))
            .Should().ThrowAsync<LigaMensalException>()).Which.Status.Should().Be(404);
        (await FluentActions.Awaiting(() => amb.Liga.RemoverManualAsync(Guid.NewGuid()))
            .Should().ThrowAsync<LigaMensalException>()).Which.Status.Should().Be(404);
    }

    [Fact]
    public async Task Manual_MesInvalido_NaoGrava()
    {
        var amb = Criar();
        var req = new SaveLigaMensalManualEntryRequest { Ano = 2026, Mes = 13, PlayerName = "X" };

        await FluentActions.Awaiting(() => amb.Liga.CriarManualAsync(req, AdminId))
            .Should().ThrowAsync<LigaMensalException>();
        amb.Db.LigaMensalManualEntries.Should().BeEmpty();
    }
}
