using CardGameStore.Common;
using CardGameStore.Data;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Interfaces;
using CardGameStore.Services.Vigia;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Services.Implementations;

public sealed class PontosAvisoService(AppDbContext db, PontosService pontos, IEmailService email,
    IPushService push, ILogger<PontosAvisoService> logger)
{
    private const string Link = "/cliente/perfil?tab=pontos";
    private const int Hora = 10;

    public async Task ExecutarRodadaAsync(DateTime agora, CancellationToken ct = default)
    {
        // Manutenção independente da janela de envio. Em cada resgate também é
        // conferido o instante exato, mesmo que o robô esteja parado.
        var ids = await db.Users.AsNoTracking().Where(u => u.PointsBalance > 0 &&
            (u.PointsExpiresAt <= agora || !db.PontosMovimentos.Any(m => m.UserId == u.Id)))
            .Select(u => u.Id).ToListAsync(ct);
        foreach (var id in ids)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var user = await db.Users.SingleAsync(u => u.Id == id, ct);
                await pontos.AbrirAsync(user, "Sistema", null, agora);
                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex) when (ex is DbUpdateException or InvalidOperationException)
            {
                logger.LogWarning(ex, "Rever saldo do cliente {Cliente} na próxima rodada.", id);
            }
            finally
            {
                db.ChangeTracker.Clear();
                pontos.Liberar();
            }
        }

        var local = Brasilia.ParaBrasilia(agora);
        if (local.Hour < Hora || local.Hour >= CrediarioAvisoService.HoraLimite || !await pontos.PorGanhoAsync()) return;
        var limite = Brasilia.DiaUtc(local.Date.AddDays(3)).FimUtc;
        var lotes = await db.PontosLotes.AsNoTracking()
            .Where(l => l.Restante > 0 && l.VenceEm > agora && l.VenceEm < limite)
            .OrderBy(l => l.VenceEm).ToListAsync(ct);
        var devidos = lotes.Where(l =>
        {
            var vence = Brasilia.ParaBrasilia(l.VenceEm);
            int dias = (vence.Date - local.Date).Days;
            // Antes das 10h30 a primeira rodada do dia pode chegar tarde.
            return dias == 3 || dias == (vence.TimeOfDay < TimeSpan.FromMinutes(630) ? 1 : 0);
        });
        foreach (var grupo in devidos.GroupBy(l => l.UserId))
        {
            var chave = $"{grupo.Key:N}-{local:yyyyMMdd}";
            if (await db.PontosAvisos.AnyAsync(a => a.Id == chave, ct)) continue;
            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == grupo.Key && u.IsActive, ct);
            if (user == null) continue;
            var partes = grupo.GroupBy(l => l.VenceEm).Select(g =>
                $"{g.Sum(l => l.Restante)} pts ({Dinheiro.Brl(g.Sum(l => l.Restante) / 100m)}) até {Brasilia.Formatar(g.Key)}");
            const string titulo = "Seus pontos estão perto de vencer";
            var texto = $"Use seus pontos antes do vencimento. {string.Join(" · ", partes)} (horário de Brasília).";
            var resumo = texto.Length <= 500 ? texto : $"Próximo vencimento em Brasília: {partes.First()}. Confira os demais no extrato.";
            db.PontosAvisos.Add(new PontosAviso { Id = chave, CriadoEm = agora });
            db.Notifications.Add(new Notification { UserId = user.Id, Title = titulo, Body = resumo, Link = Link, CreatedAt = agora });
            try { await db.SaveChangesAsync(ct); }
            catch (DbUpdateException)
            {
                db.ChangeTracker.Clear();
                if (await db.PontosAvisos.AnyAsync(a => a.Id == chave, ct)) continue;
                throw;
            }

            try { await push.SendAsync(user.Id, titulo, resumo, Link); }
            catch (Exception ex) { logger.LogWarning(ex, "Falha no push de pontos de {Cliente}", user.Id); }
            if (string.IsNullOrWhiteSpace(user.Email)) continue;
            try { await email.SendPontosLembreteAsync(user.Email, user.Name, titulo, texto); }
            catch (Exception ex) { logger.LogWarning(ex, "Falha no e-mail de pontos de {Cliente}", user.Id); }
        }
    }
}

public sealed class PontosAvisoBackgroundService(IServiceScopeFactory scopes,
    ILogger<PontosAvisoBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        const string nome = "Pontos (vencimentos)";
        var intervalo = TimeSpan.FromMinutes(30);
        BatimentoRobos.Iniciou(nome, TimeSpan.FromMinutes(3), intervalo);
        await Task.Delay(TimeSpan.FromMinutes(3), ct);
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<PontosAvisoService>().ExecutarRodadaAsync(DateTime.UtcNow, ct);
                BatimentoRobos.Bateu(nome);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                BatimentoRobos.Falhou(nome, ex);
                logger.LogError(ex, "Erro na rodada de vencimentos de pontos.");
            }
            await Task.Delay(intervalo, ct);
        }
    }
}
