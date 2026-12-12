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
/// Tre utfall, inte två. Ett avvisat försök på grund av taket är något annat
/// än fel lösenord, och klienten ska kunna säga det till användaren – annars
/// står hen och skriver rätt lösenord om och om igen.
/// </summary>
public enum LoginUtfall
{
    Lyckad = 1,
    FelUppgifter = 2,
    ForMangaForsok = 3
}

public sealed record LoginSvar(LoginUtfall Utfall, LoginResult? Resultat, TimeSpan ÅterstårAvLåsning)
{
    public static LoginSvar Fel() => new(LoginUtfall.FelUppgifter, null, TimeSpan.Zero);
    public static LoginSvar Låst(TimeSpan kvar) => new(LoginUtfall.ForMangaForsok, null, kvar);
    public static LoginSvar Ok(LoginResult resultat) => new(LoginUtfall.Lyckad, resultat, TimeSpan.Zero);
}

/// <summary>
/// Inloggning med tak för antalet försök (vecka 4, Övning 13).
///
/// Felmeddelandet skiljer inte på okänt konto och fel lösenord – annars blir
/// inloggningen en lista över vilka konton som finns. Av samma skäl räknas
/// missarna på den <b>inskickade</b> adressen och inte på ett hittat konto:
/// kunde bara riktiga konton låsas vore låsningen själv ett svar på frågan.
/// </summary>
public sealed class LoginUser(
    IUserRepository users,
    ILoginAttemptRepository attempts,
    IPasswordHasher hasher,
    ITokenIssuer tokens,
    IUnitOfWork unitOfWork,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<LoginSvar> ExecuteAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return LoginSvar.Fel();

        var nyckel = email.Trim().ToLowerInvariant();
        var nu = clock.Now;

        var försök = await attempts.ByEmailAsync(nyckel, ct);

        if (försök is not null && försök.ÄrLåst(nu))
        {
            securityLog.Denied(Guid.Empty, UserRole.Admin, $"login/{nyckel}", "kontot är låst efter för många försök");
            return LoginSvar.Låst(försök.ÅterstårAvLåsning(nu));
        }

        var user = await users.ByEmailAsync(nyckel, ct);
        var lyckades = user is not null && hasher.Verify(password, user.PasswordHash);

        if (!lyckades)
        {
            if (försök is null)
            {
                försök = new LoginAttempt(nyckel);
                await attempts.AddAsync(försök, ct);
            }

            försök.RegistreraMiss(nu);
            await unitOfWork.SaveChangesAsync(ct);

            // Blev det här försöket det som fyllde taket ska svaret säga det
            // direkt, inte vid nästa försök. Annars får användaren "fel
            // lösenord" på sitt sista försök och "låst" på ett försök hen inte
            // gjort.
            return försök.ÄrLåst(nu)
                ? LoginSvar.Låst(försök.ÅterstårAvLåsning(nu))
                : LoginSvar.Fel();
        }

        if (försök is not null)
        {
            försök.Nollställ();
            await unitOfWork.SaveChangesAsync(ct);
        }

        var (token, expiresAt) = tokens.Issue(user!);

        return LoginSvar.Ok(new LoginResult(token, expiresAt, user!.Email, user.DisplayName, user.Role,
            user.DealerId, user.TechnicianId));
    }
}
