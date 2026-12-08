using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Application.UseCases;

/// <summary>Hashning av lösenord. Inga lösenord i klartext (NFR-5).</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

/// <summary>
/// Utfärdar token med roll-claims. DealerId och TechnicianId ligger i token,
/// aldrig i anropets kropp.
/// </summary>
public interface ITokenIssuer
{
    (string Token, DateTimeOffset ExpiresAt) Issue(AppUser user);
}

public sealed record LoginResult(
    string Token,
    DateTimeOffset ExpiresAt,
    string Email,
    string DisplayName,
    UserRole Role,
    Guid? DealerId,
    Guid? TechnicianId);

/// <summary>
/// Inloggning, sprint 1. Felmeddelandet skiljer inte på okänt konto och fel
/// lösenord – annars blir inloggningen en lista över vilka konton som finns.
/// </summary>
public sealed class LoginUser(IUserRepository users, IPasswordHasher hasher, ITokenIssuer tokens)
{
    public async Task<LoginResult?> ExecuteAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        var user = await users.ByEmailAsync(email.Trim().ToLowerInvariant(), ct);

        if (user is null || !hasher.Verify(password, user.PasswordHash))
            return null;

        var (token, expiresAt) = tokens.Issue(user);

        return new LoginResult(token, expiresAt, user.Email, user.DisplayName, user.Role,
            user.DealerId, user.TechnicianId);
    }
}
