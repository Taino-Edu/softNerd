using System.Collections.Concurrent;
using CardGameStore.Configuration;
using CardGameStore.Common;
using CardGameStore.Data;
using CardGameStore.Models.PostgreSQL;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Services.Implementations;

/// <summary>O chamador salva os lançamentos e a operação de origem no mesmo SaveChanges.</summary>
public sealed class PontosService(AppDbContext db, FuncionalidadesService? chaves = null) : IDisposable
{
    // Uma operação de pontos por cliente de cada vez: a segunda espera e enxerga o saldo já gravado.
    // Entre duas cópias da API (troca de versão) quem barra é o índice único ux_pontos_ordem.
    private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> Filas = new();
    private readonly HashSet<Guid> _travados = [];

    /// <summary>
    /// Entra na fila do cliente. Chamar ANTES de ler a comanda/venda que vai mudar: quem espera
    /// precisa enxergar que ela já foi fechada ou estornada. Solta no fim do escopo (Dispose).
    /// </summary>
    public async Task TravarAsync(Guid clienteId, CancellationToken ct = default)
    {
        if (_travados.Contains(clienteId)) return;
        if (!await Filas.GetOrAdd(clienteId, _ => new(1, 1)).WaitAsync(TimeSpan.FromSeconds(20), ct))
            throw new InvalidOperationException("Outra operação deste cliente ainda está em andamento. Tente de novo em instantes.");
        _travados.Add(clienteId);
    }

    /// <summary>Solta a fila antes do fim do escopo. Só pra quem percorre vários clientes (o robô).</summary>
    public void Liberar()
    {
        foreach (var id in _travados) Filas[id].Release();
        _travados.Clear();
    }

    public void Dispose() => Liberar();

    // Dezembro inteiro → 5 de fevereiro. O mês do crédito é o de Brasília.
    // O Postgres guarda microssegundos. Evita arredondar a validade para o dia 6.
    public static DateTime VencimentoMensal(DateTime ganhoUtc)
    {
        var local = Brasilia.ParaBrasilia(ganhoUtc);
        var diaCinco = new DateTime(local.Year, local.Month, 5).AddMonths(2);
        return Brasilia.DiaUtc(diaCinco).FimUtc.AddTicks(-10);
    }

    public async Task<bool> PorGanhoAsync() =>
        chaves == null || await chaves.LigadaAsync(Funcionalidades.PontosPorGanho);

    public async Task<ContaPontos> AbrirAsync(User cliente, string origem, Guid? autor, DateTime? instante = null)
    {
        await TravarAsync(cliente.Id);
        var agora = instante ?? DateTime.UtcNow;
        // O último lançamento é lido primeiro: se outra cópia da API gravar no meio da leitura,
        // a ordem repete e o banco recusa, em vez de o saldo parecer divergente.
        var ult = await db.PontosMovimentos.Where(m => m.UserId == cliente.Id)
            .OrderByDescending(m => m.Ordem).FirstOrDefaultAsync();
        await LerDoBancoAsync(cliente);
        var lotes = await db.PontosLotes.Where(l => l.UserId == cliente.Id && l.Restante > 0)
            .OrderBy(l => l.VenceEm).ThenBy(l => l.Id).ToListAsync();
        var conta = new ContaPontos(db, cliente, origem, autor, agora, lotes, ult?.Ordem ?? 0, await PorGanhoAsync());
        if (lotes.Sum(l => l.Restante) != cliente.PointsBalance) conta.Conciliar(ult);
        conta.Expirar();
        return conta;
    }

    // O cliente e os lotes podem ter sido carregados antes de entrar na fila.
    private async Task LerDoBancoAsync(User cliente)
    {
        foreach (var e in db.ChangeTracker.Entries<PontosLote>()
                     .Where(e => e.State == EntityState.Unchanged && e.Entity.UserId == cliente.Id).ToList())
            e.State = EntityState.Detached;

        var atual = await db.Users.AsNoTracking().Where(u => u.Id == cliente.Id)
            .Select(u => new { u.PointsBalance, u.PointsExpiresAt }).FirstOrDefaultAsync();
        if (atual == null) return;
        var saldo = db.Entry(cliente).Property(u => u.PointsBalance);
        var prazo = db.Entry(cliente).Property(u => u.PointsExpiresAt);
        saldo.CurrentValue = saldo.OriginalValue = atual.PointsBalance;
        prazo.CurrentValue = prazo.OriginalValue = atual.PointsExpiresAt;
    }

    // Projeção para consultas entre rodadas do robô. Não altera a entidade rastreada.
    public async Task AtualizarLeituraAsync(IEnumerable<User> clientes)
    {
        var agora = DateTime.UtcNow;
        var vencidos = clientes.Where(u => u.PointsBalance > 0 && u.PointsExpiresAt <= agora).ToList();
        if (vencidos.Count == 0) return;
        var ids = vencidos.Select(u => u.Id).ToList();
        var ativos = (await db.PontosLotes.AsNoTracking()
            .Where(l => ids.Contains(l.UserId) && l.Restante > 0 && l.VenceEm > agora)
            .ToListAsync()).ToLookup(l => l.UserId);
        foreach (var u in vencidos)
        {
            u.PointsBalance = ativos[u.Id].Sum(l => l.Restante);
            if (u.PointsBalance > 0) u.PointsExpiresAt = ativos[u.Id].Min(l => l.VenceEm);
        }
    }

    public async Task<int> QuantidadeProximoVencimentoAsync(User cliente)
    {
        if (cliente.PointsBalance <= 0 || cliente.PointsExpiresAt == null) return 0;
        var quantidade = await db.PontosLotes
            .Where(l => l.UserId == cliente.Id && l.VenceEm == cliente.PointsExpiresAt)
            .SumAsync(l => l.Restante);
        // Antes da primeira importação, o cadastro ainda tem um único prazo.
        return quantidade == 0 ? cliente.PointsBalance : quantidade;
    }

    public async Task<object?> ExtratoAsync(Guid clienteId, bool admin, int? antes)
    {
        var cliente = await db.Users.FindAsync(clienteId);
        if (cliente == null) return null;
        var conta = await AbrirAsync(cliente, "Sistema", null);
        await db.SaveChangesAsync();
        var movimentos = await db.PontosMovimentos.AsNoTracking()
            .Where(m => m.UserId == clienteId && (antes == null || m.Ordem < antes))
            .OrderByDescending(m => m.Ordem).Take(30)
            .Select(m => new { m.Ordem, m.Tipo, m.Origem, m.Quantidade, m.Saldo,
                Quando = DateTime.SpecifyKind(m.Quando, DateTimeKind.Utc),
                VenceEm = DateTime.SpecifyKind(m.VenceEm, DateTimeKind.Utc), m.LoteId,
                Motivo = admin ? m.Motivo : null, Responsavel = admin ? db.Users.Where(u => u.Id == m.Responsavel).Select(u => u.Name).FirstOrDefault() : null }).ToListAsync();
        var vencimentos = conta.Ativos.GroupBy(l => l.VenceEm).Select(g => new
        {
            VenceEm = DateTime.SpecifyKind(g.Key, DateTimeKind.Utc),
            Restante = g.Sum(l => l.Restante)
        }).ToList();
        return new { saldo = cliente.PointsBalance, mensal = conta.PorGanho, vencimentos, movimentos };
    }
}

public sealed class ContaPontos(AppDbContext db, User cliente, string origem, Guid? autor, DateTime agora,
    List<PontosLote> lotes, int ordem, bool porGanho)
{
    public bool PorGanho => porGanho;
    internal DateTime ValidadeDoCredito => porGanho ? PontosService.VencimentoMensal(agora) : agora.AddDays(30);
    public IEnumerable<PontosLote> Ativos => lotes.Where(l => l.Restante > 0).OrderBy(l => l.VenceEm);

    private void Lancar(PontosLote lote, int delta, string tipo, string? motivo = null, bool sistema = false)
    {
        lote.Restante = checked(lote.Restante + delta);
        cliente.PointsBalance = checked(cliente.PointsBalance + delta);
        cliente.PointsExpiresAt = Ativos.Select(l => (DateTime?)l.VenceEm).FirstOrDefault()
            ?? (tipo == "Expiração" ? lote.VenceEm : null);
        cliente.UpdatedAt = agora;
        db.PontosMovimentos.Add(new PontosMovimento
        {
            UserId = cliente.Id, LoteId = lote.Id, Ordem = ++ordem, Tipo = tipo,
            Origem = sistema ? "Sistema" : origem, Responsavel = sistema ? null : autor,
            Quantidade = delta, Saldo = cliente.PointsBalance, Quando = agora,
            VenceEm = lote.VenceEm, Motivo = motivo
        });
    }

    private PontosLote Novo(DateTime vence)
    {
        var lote = new PontosLote { UserId = cliente.Id, VenceEm = vence };
        db.PontosLotes.Add(lote);
        lotes.Add(lote);
        return lote;
    }

    /// <summary>
    /// O saldo do cadastro é o que o cliente vê, então vale ele: a diferença pros lotes vira lançamento.
    /// Acontece no saldo anterior ao extrato (importa uma vez, sem renovar a validade) e quando o saldo
    /// mudou por fora — SQL manual ou uma versão antiga da API no ar. Nunca trava a venda por isso.
    /// </summary>
    internal void Conciliar(PontosMovimento? ultimo)
    {
        var saldo = Math.Max(0, cliente.PointsBalance);
        var prazo = cliente.PointsExpiresAt;
        // Prazo que o extrato já conhecia não diz nada sobre os pontos novos.
        var conhecido = lotes.Count > 0 ? lotes[0].VenceEm : ultimo?.VenceEm;
        if (ultimo != null && prazo == conhecido) prazo = null;
        // Na virada pro ciclo mensal o saldo antigo ainda válido ganha o prazo do mês (decisão do
        // Maikon, 21/12): sem isso, quem tinha pontos vencendo em dias os perdia mesmo comprando,
        // porque compra nova não renova mais o saldo. Vencido continua vencido.
        if (ultimo == null && porGanho && (prazo == null || prazo > agora) && (prazo ?? DateTime.MinValue) < ValidadeDoCredito)
            prazo = ValidadeDoCredito;
        // A versão antiga renova o saldo inteiro a cada ganho: mantém o prazo que o cliente viu.
        if (ultimo != null && prazo != null)
            foreach (var l in lotes.Where(l => l.VenceEm < prazo)) l.VenceEm = prazo.Value;

        cliente.PointsBalance = lotes.Sum(l => l.Restante);
        var diferenca = saldo - cliente.PointsBalance;
        var tipo = ultimo == null ? "Saldo inicial" : "Ajuste";
        var motivo = ultimo == null ? null : "Saldo alterado fora do extrato";
        if (diferenca > 0) Lancar(Novo(prazo ?? ValidadeDoCredito), diferenca, tipo, motivo, sistema: true);
        foreach (var l in Ativos.ToList())
        {
            if (diferenca >= 0) break;
            var retirados = Math.Min(l.Restante, -diferenca);
            Lancar(l, -retirados, tipo, motivo, sistema: true);
            diferenca += retirados;
        }
    }

    internal void Expirar()
    {
        foreach (var l in Ativos.Where(l => l.VenceEm <= agora).ToList())
            Lancar(l, -l.Restante, "Expiração", sistema: true);
    }

    public void Creditar(int pontos, string? motivo = null)
    {
        if (pontos <= 0) throw new InvalidOperationException("Quantidade de pontos inválida.");
        var vence = ValidadeDoCredito;
        // FALLBACK da chave "pontos-por-ganho": novo crédito renova o saldo válido inteiro.
        if (!porGanho)
            foreach (var l in Ativos.ToList()) l.VenceEm = vence;
        Lancar(Novo(vence), pontos, origem == "Admin" ? "Crédito manual" : "Ganho", motivo);
    }

    public void Debitar(int pontos, string tipo = "Resgate")
    {
        if (pontos <= 0) throw new InvalidOperationException("Quantidade de pontos inválida.");
        if (cliente.PointsExpiresAt <= agora) throw new InvalidOperationException("Os pontos estão expirados.");
        if (pontos > cliente.PointsBalance) throw new InvalidOperationException($"Saldo insuficiente. Disponível: {cliente.PointsBalance} pontos.");
        foreach (var l in Ativos.ToList())
        {
            var usados = Math.Min(l.Restante, pontos);
            Lancar(l, -usados, tipo);
            pontos -= usados;
            if (pontos == 0) break;
        }
    }

    // Na reserva o saldo já diminuiu. No fechamento registra a confirmação sem cobrar de novo.
    public async Task ConfirmarReservaAsync()
    {
        var registros = await db.PontosMovimentos.Where(m => m.UserId == cliente.Id && m.Origem == origem &&
            (m.Tipo == "Reserva" || m.Tipo == "Devolução")).ToListAsync();
        foreach (var grupo in registros.GroupBy(m => m.LoteId).Where(g => g.Sum(m => m.Quantidade) < 0))
        {
            var lote = (await db.PontosLotes.FindAsync(grupo.Key))!;
            Lancar(lote, 0, "Reserva confirmada");
        }
    }

    // Desfaz primeiro a última parcela reservada. Uma devolução nunca cria mais 30 dias.
    public async Task DevolverAsync(int pontos, DateTime? validadeLegada = null)
    {
        if (pontos <= 0) return;
        var registros = await db.PontosMovimentos.Where(m => m.UserId == cliente.Id && m.Origem == origem &&
            (m.Tipo == "Reserva" || m.Tipo == "Resgate" || m.Tipo == "Devolução")).ToListAsync();
        var parcelas = registros.GroupBy(m => m.LoteId).OrderByDescending(g => g.Max(m => m.Ordem));
        var cancelados = await db.PontosMovimentos.Where(m => m.UserId == cliente.Id && m.Tipo == "Estorno")
            .Select(m => m.LoteId).ToListAsync();
        foreach (var g in parcelas)
        {
            int qtd = Math.Min(pontos, -g.Sum(m => m.Quantidade));
            if (qtd <= 0) continue;
            var lote = (await db.PontosLotes.FindAsync(g.Key))!;
            if (!lotes.Contains(lote)) lotes.Add(lote);
            Lancar(lote, qtd, "Devolução");
            if (cancelados.Contains(lote.Id))
                Lancar(lote, -qtd, "Crédito cancelado", sistema: true);
            pontos -= qtd;
            if (pontos == 0) break;
        }
        if (pontos > 0)
        {
            if (registros.Count != 0) throw new InvalidOperationException("Devolução superior aos pontos utilizados.");
            Lancar(Novo(validadeLegada ?? cliente.PointsExpiresAt ?? agora), pontos, "Devolução", "Compra anterior ao extrato");
        }
        Expirar();
    }

    public async Task EstornarAsync(int usados, int ganhosLegados, DateTime dataCompra)
    {
        var historico = await db.PontosMovimentos.Where(m => m.UserId == cliente.Id && m.Origem == origem).ToListAsync();
        if (historico.Any(m => m.Tipo == "Estorno")) throw new InvalidOperationException("Pontos já estornados.");
        await DevolverAsync(usados, dataCompra.AddDays(30));
        var ganho = historico.FirstOrDefault(m => m.Tipo == "Ganho");
        if (ganho != null)
        {
            // Um estorno não pode retirar pontos de outra compra nem descontar o que já venceu.
            var lote = (await db.PontosLotes.FindAsync(ganho.LoteId))!;
            Lancar(lote, -lote.Restante, "Estorno");
        }
        else if (historico.Count == 0 && ganhosLegados > 0 && cliente.PointsBalance > 0 && dataCompra.AddDays(30) > agora)
            Debitar(Math.Min(ganhosLegados, cliente.PointsBalance), "Estorno");
    }
}
