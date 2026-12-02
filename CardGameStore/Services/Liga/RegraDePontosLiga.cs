// =============================================================================
// RegraDePontosLiga.cs — quantos pontos cada colocação vale na Liga (chave "liga-ponto-participacao")
//
// Regra antiga: 1º=10, 2º=7, 3º=5, 4º=3, demais=1 — o ponto de participação só ia pra quem
// ficava fora do Top 4.
// Regra nova (pedido do Maikon, 30/11/2026): o ponto de participação é "um plus" pra todo mundo,
// somado à colocação: 1º=11, 2º=8, 3º=6, 4º=4, demais=1. Vale a partir de novembro/2026 (o mês
// em que ele pediu, corrigido pelo histórico); os meses antes disso já foram premiados e ficam
// como estavam.
//
// Os pontos não são gravados em lugar nenhum: o ranking soma as colocações na hora. Por isso
// trocar a regra recalcula o mês sozinho, e desligar a chave volta tudo pra regra antiga.
// =============================================================================

using CardGameStore.Common;
using CardGameStore.Configuration;
using CardGameStore.Data;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Services.Liga;

public sealed class RegraDePontosLiga(bool participacaoPraTodos)
{
    /// <summary>Primeiro mês com o ponto de participação pra todos: novembro/2026, no calendário de Brasília.</summary>
    public static readonly DateTime DesdeUtc = Brasilia.DiaUtc(new DateTime(2026, 11, 1)).InicioUtc;

    /// <summary>A chave está ligada (a data de corte ainda vale por cima dela).</summary>
    public bool ParticipacaoPraTodos { get; } = participacaoPraTodos;

    /// <summary>Lê a chave "liga-ponto-participacao" (linha no banco, senão o padrão do catálogo).</summary>
    public static async Task<RegraDePontosLiga> CarregarAsync(AppDbContext db)
    {
        var mudada = await db.FuncionalidadesEstado.AsNoTracking()
            .Where(f => f.Codigo == Funcionalidades.LigaPontoParticipacao)
            .Select(f => (bool?)f.Ligada)
            .FirstOrDefaultAsync();
        return new RegraDePontosLiga(mudada ?? Funcionalidades.Buscar(Funcionalidades.LigaPontoParticipacao)!.Padrao);
    }

    /// <summary>A regra nova vale para um evento que começou neste instante (UTC)?</summary>
    public bool ValeParticipacao(DateTime inicioDoEventoUtc) => ParticipacaoPraTodos && inicioDoEventoUtc >= DesdeUtc;

    /// <summary>Pontos de uma colocação num evento que começou em <paramref name="inicioDoEventoUtc"/>.</summary>
    public int Pontos(int colocacao, DateTime inicioDoEventoUtc) =>
        ValeParticipacao(inicioDoEventoUtc) ? ComParticipacao(colocacao) : LigaMensalService.PontosPorColocacao(colocacao);

    /// <summary>Regra nova: colocação do Top 4 + 1 de participação; os demais, só a participação.</summary>
    public static int ComParticipacao(int colocacao) =>
        colocacao <= 4 ? LigaMensalService.PontosPorColocacao(colocacao) + 1 : 1;
}
