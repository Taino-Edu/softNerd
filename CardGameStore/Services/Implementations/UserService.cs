// =============================================================================
// UserService.cs — Implementação do serviço de usuários e pontos
// =============================================================================

using CardGameStore.Data;
using CardGameStore.DTOs;
using CardGameStore.Models.PostgreSQL;
using CardGameStore.Services.Interfaces;
using CardGameStore.Validation;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Services.Implementations;

public class UserService : IUserService
{
    private readonly AppDbContext          _db;
    private readonly ILogger<UserService>  _logger;
    private readonly PontosService _pontos;

    public UserService(AppDbContext db, ILogger<UserService> logger, PontosService? pontos = null)
    {
        _db     = db;
        _logger = logger;
        _pontos = pontos ?? new(db);
    }

    public async Task<IEnumerable<UserSummaryDto>> GetAllAsync(string? search = null, string? role = null)
    {
        var query = _db.Users
            .Include(u => u.Perfil)
            .Where(u => u.IsActive && (role == null ? u.Role == UserRole.Customer : u.Role == role))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(u =>
                u.Name.ToLower().Contains(search) ||
                (u.Cpf != null && u.Cpf.Contains(search)) ||
                (u.WhatsApp != null && u.WhatsApp.Contains(search)));
        }

        var users = await query.AsNoTracking()
            .OrderBy(u => u.Name)
            .ToListAsync();
        await _pontos.AtualizarLeituraAsync(users);

        return users.Select(MapToSummary);
    }

    public async Task<UserSummaryDto?> GetByIdAsync(Guid id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user != null) await _pontos.AtualizarLeituraAsync([user]);
        return user == null ? null : MapToSummary(user);
    }

    public async Task<UserProfileDto?> GetProfileAsync(Guid userId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return null;
        await _pontos.AtualizarLeituraAsync([user]);

        return new UserProfileDto
        {
            Id              = user.Id,
            Name            = user.Name,
            Email           = user.Email,
            Cpf             = user.Cpf,
            WhatsApp        = user.WhatsApp,
            ProfileImageUrl = user.ProfileImageUrl,
            Role            = user.Role,
            PointsBalance   = GetEffectivePoints(user),
            PointsExpiring  = await _pontos.QuantidadeProximoVencimentoAsync(user),
            PointsExpiresAt = user.PointsExpiresAt is DateTime prazo ? DateTime.SpecifyKind(prazo, DateTimeKind.Utc) : null,
            PointsExpired   = IsExpired(user),
            BalanceInCents  = user.BalanceInCents,
            CreatedAt       = user.CreatedAt,
            HasPassword     = user.PasswordHash != null,
            // Completo = consegue entrar de novo e a loja consegue falar com ele: e-mail + senha,
            // ou Google + WhatsApp (o Google já confirma o e-mail; WhatsApp é o que falta)
            ProfileComplete = user.Email != null
                              && (user.PasswordHash != null || (user.GoogleSub != null && user.WhatsApp != null)),
            EntrouComGoogle = user.GoogleSub != null,
            PokemonFavorito      = user.PokemonFavorito,
            PokemonFavoritoShiny = user.PokemonFavoritoShiny,
        };
    }

    public async Task<UserSummaryDto> AddPointsAsync(Guid userId, AddPointsRequest request, Guid adminId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        var conta = await _pontos.AbrirAsync(user, "Admin", adminId);
        conta.Creditar(request.Points, request.Reason);

        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Admin {AdminId} adicionou {Points} pontos ao usuário {UserId} ({Name}). Motivo: {Reason}",
            adminId, request.Points, userId, user.Name, request.Reason ?? "não informado");

        return MapToSummary(user);
    }

    public async Task DeductPointsAsync(Guid userId, int points)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        var conta = await _pontos.AbrirAsync(user, "Débito", null);
        conta.Debitar(points);
        await _db.SaveChangesAsync();
    }

    public async Task<UserSummaryDto> AdjustBalanceAsync(Guid userId, AdjustBalanceRequest request, Guid adminId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        var novoSaldo = user.BalanceInCents + request.AmountInCents;
        if (novoSaldo < 0)
            throw new InvalidOperationException(
                $"Saldo insuficiente. Disponível: {Common.Dinheiro.Brl(user.BalanceInCents / 100m)}, débito solicitado: {Common.Dinheiro.Brl(Math.Abs(request.AmountInCents) / 100m)}.");

        user.BalanceInCents = novoSaldo;
        user.UpdatedAt      = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Admin {AdminId} ajustou saldo do usuário {UserId}: {Amount} centavos. Motivo: {Reason}. Novo saldo: {Saldo} centavos.",
            adminId, userId, request.AmountInCents, request.Reason ?? "não informado", novoSaldo);

        return MapToSummary(user);
    }

    // ── LGPD — Direitos do titular ────────────────────────────────────────────

    public async Task<UserProfileDto> UpdateProfileImageAsync(Guid userId, string? imageUrl)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        user.ProfileImageUrl = imageUrl;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        _logger.LogInformation("Usuário {UserId} atualizou sua foto de perfil.", userId);

        return (await GetProfileAsync(userId))!;
    }

    public async Task<UserProfileDto> UpdateMeAsync(Guid userId, UpdateMeRequest request)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        // Atualiza apenas os campos fornecidos pelo titular
        if (!string.IsNullOrWhiteSpace(request.Name))
            user.Name = request.Name.Trim();

        if (request.Email is not null)
        {
            var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();

            // Conta com senha NÃO pode ficar sem e-mail: é a credencial de login e o
            // caminho da redefinição de senha. Antes desta regra o titular conseguia
            // apagar o próprio e-mail e quebrar os dois (incidente real em produção).
            if (email is null && user.PasswordHash is not null)
                throw new InvalidOperationException(
                    "Sua conta usa e-mail e senha para entrar — o e-mail não pode ser removido. Se preferir, troque por outro e-mail.");

            if (email is not null && email != user.Email)
            {
                var emailEmUso = await _db.Users.AnyAsync(u => u.Id != userId && u.Email == email);
                if (emailEmUso)
                    throw new InvalidOperationException($"Já existe uma conta com o e-mail {email}.");
            }
            user.Email = email;
        }

        if (request.WhatsApp is not null)
        {
            var whatsApp = string.IsNullOrWhiteSpace(request.WhatsApp) ? null : request.WhatsApp.Trim();
            if (whatsApp is not null && whatsApp != user.WhatsApp)
            {
                var whatsAppEmUso = await _db.Users.AnyAsync(u => u.Id != userId && u.WhatsApp == whatsApp);
                if (whatsAppEmUso)
                    throw new InvalidOperationException($"Já existe uma conta com o WhatsApp {whatsApp}.");
            }
            user.WhatsApp = whatsApp;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Titular {UserId} atualizou seus dados pessoais (LGPD retificação).", userId);

        return (await GetProfileAsync(userId))!;
    }

    public async Task AnonimizarAsync(Guid userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        // Anonimização LGPD — dados pessoais substituídos por valores neutros.
        // O registro é mantido para preservar integridade referencial com comandas e crediários.
        user.Name      = "Usuário Removido";
        user.Email     = null;
        user.Cpf       = null;
        user.WhatsApp  = null;
        user.IsActive  = false;
        user.DeletedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        // Invalida tokens de sessão ativos, na coluna antiga e nas sessões por dispositivo
        user.RefreshToken       = null;
        user.RefreshTokenExpiry = null;
        await RevogarSessoesAsync(user.Id);

        await _db.SaveChangesAsync();

        _logger.LogInformation("Titular {UserId} anonimizado via LGPD (direito de exclusão).", userId);
    }

    // ── Admin ─────────────────────────────────────────────────────────────────

    public async Task<UserSummaryDto> AdminCreateUserAsync(AdminCreateUserRequest request, Guid adminId)
    {
        // Duplicidade de e-mail, CPF e WhatsApp — mesma regra do cadastro pelo site,
        // comparando normalizado (o balcão digita com ponto, traço e parênteses).
        var emailNorm    = Identificadores.NormalizarEmail(request.Email);
        var cpfNorm      = Identificadores.NormalizarCpf(request.Cpf);
        var whatsAppNorm = Identificadores.NormalizarWhatsApp(request.WhatsApp);

        if (cpfNorm is not null && !CpfValidAttribute.ValidarCpf(cpfNorm))
            throw new InvalidOperationException("CPF inválido — confira os números digitados.");

        await AuthService.GarantirIdentificadoresLivresAsync(_db, emailNorm, cpfNorm, whatsAppNorm);

        var role = request.Role == UserRole.Operator ? UserRole.Operator : UserRole.Customer;

        if (role == UserRole.Operator)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new InvalidOperationException("E-mail é obrigatório para Operadores.");
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new InvalidOperationException("Senha é obrigatória para Operadores.");
        }

        var user = new User
        {
            Name      = request.Name.Trim(),
            Cpf       = cpfNorm,
            WhatsApp  = whatsAppNorm,
            Email     = emailNorm,
            Role      = role,
            PerfilId  = role == UserRole.Operator ? request.PerfilId : null,
            IsActive  = true,
            ConsentAt = DateTime.UtcNow,
        };

        if (!string.IsNullOrWhiteSpace(request.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Admin {AdminId} criou conta para o cliente {UserId} ({Name}).",
            adminId, user.Id, user.Name);

        return MapToSummary(user);
    }

    public async Task AdminResetPasswordAsync(Guid userId, AdminResetPasswordRequest request, Guid adminId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        user.PasswordHash           = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12);
        user.RefreshToken           = null;
        user.RefreshTokenExpiry     = null;
        user.PasswordResetToken     = null;
        user.PasswordResetTokenExpiry = null;
        user.FalhasLogin            = 0;    // senha nova: destrava a conta
        user.LoginBloqueadoAte      = null;
        user.UpdatedAt              = DateTime.UtcNow;

        // Senha trocada pelo admin tem que cortar os dispositivos já logados.
        await RevogarSessoesAsync(user.Id);

        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Admin {AdminId} redefiniu a senha do usuário {UserId} ({Name}).",
            adminId, userId, user.Name);
    }

    public async Task<UserSummaryDto> AdminUpdateUserAsync(Guid userId, AdminUpdateUserRequest request)
    {
        var user = await _db.Users.Include(u => u.Perfil).FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        if (!string.IsNullOrWhiteSpace(request.Name))
            user.Name = request.Name.Trim();

        // Correção de cadastro passa pela mesma checagem normalizada — trocar o CPF de um
        // cliente pelo de outro que já existe é o mesmo problema do cadastro duplicado.
        var emailEdit    = request.Email    is null ? null : Identificadores.NormalizarEmail(request.Email);
        var cpfEdit      = request.Cpf      is null ? null : Identificadores.NormalizarCpf(request.Cpf);
        var whatsAppEdit = request.WhatsApp is null ? null : Identificadores.NormalizarWhatsApp(request.WhatsApp);

        if (cpfEdit is not null && !CpfValidAttribute.ValidarCpf(cpfEdit))
            throw new InvalidOperationException("CPF inválido — confira os números digitados.");

        await AuthService.GarantirIdentificadoresLivresAsync(
            _db,
            request.Email    is not null ? emailEdit    : null,
            request.Cpf      is not null ? cpfEdit      : null,
            request.WhatsApp is not null ? whatsAppEdit : null,
            ignorarUserId: userId);

        if (request.Email    is not null) user.Email    = emailEdit;
        if (request.Cpf      is not null) user.Cpf      = cpfEdit;
        if (request.WhatsApp is not null) user.WhatsApp = whatsAppEdit;

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Admin corrigiu os dados do usuário {UserId} ({Name}).", userId, user.Name);

        return MapToSummary(user);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static bool IsExpired(User user) =>
        user.PointsExpiresAt.HasValue && user.PointsExpiresAt.Value <= DateTime.UtcNow;

    private static int GetEffectivePoints(User user) =>
        IsExpired(user) ? 0 : user.PointsBalance;

    /// <summary>
    /// Revoga as sessões por dispositivo do usuário (user_sessions). Não salva —
    /// quem chama já faz o SaveChanges do próprio fluxo.
    /// </summary>
    private async Task RevogarSessoesAsync(Guid userId)
    {
        var sessoes = await _db.UserSessions
            .Where(s => s.UserId == userId && s.RevokedAt == null)
            .ToListAsync();

        var agora = DateTime.UtcNow;
        foreach (var s in sessoes) s.RevokedAt = agora;
    }

    public static UserSummaryDto MapToSummary(User user) => new()
    {
        Id              = user.Id,
        Name            = user.Name,
        Email           = user.Email,
        Cpf             = user.Cpf,
        WhatsApp        = user.WhatsApp,
        ProfileImageUrl = user.ProfileImageUrl,
        Role            = user.Role,
        PerfilId        = user.PerfilId,
        PerfilNome      = user.Perfil?.Nome,
        PointsBalance   = IsExpired(user) ? 0 : user.PointsBalance,
        PointsExpiresAt = user.PointsExpiresAt is DateTime prazo ? DateTime.SpecifyKind(prazo, DateTimeKind.Utc) : null,
        PointsExpired   = IsExpired(user),
        BalanceInCents  = user.BalanceInCents,
        IsActive        = user.IsActive,
        CreatedAt       = user.CreatedAt,
    };
}
