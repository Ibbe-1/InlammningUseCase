using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Application.Abstractions;

/// <summary>Tiden som beroende, så att förfallodatum och deadlines går att testa.</summary>
public interface IClock
{
    DateTimeOffset Now { get; }
}

/// <summary>
/// Den inloggade användaren, hämtad ur tokens claims. Roll, DealerId och
/// TechnicianId kommer härifrån – aldrig ur anropets kropp eller query, för då
/// vore behörigheten en fråga om att byta ett värde (07, Säkerhet).
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid Id { get; }
    UserRole Role { get; }
    Guid? DealerId { get; }
    Guid? TechnicianId { get; }

    /// <summary>Satt för Regionkontor. Null = hela nätverket.</summary>
    string? Region { get; }
}

/// <summary>NFR-8 och AK-13.4: varje nekad begäran ska lämna spår.</summary>
public interface ISecurityLog
{
    void Denied(Guid userId, UserRole role, string resource, string reason);
}

public interface IAdvisoryRepository
{
    Task<Advisory?> GetAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Advisory advisory, CancellationToken ct = default);

    /// <summary>Publicerade råd för en verkstad. Utkast syns aldrig (AK-02.8).</summary>
    Task<IReadOnlyList<Advisory>> ForDealerAsync(Guid dealerId, CancellationToken ct = default);

    Task<IReadOnlyList<Advisory>> ForTechnicianAsync(Guid technicianId, CancellationToken ct = default);
    Task<IReadOnlyList<Advisory>> ForAnalystAsync(Guid analystId, CancellationToken ct = default);

    /// <summary>Underlag för nyckeltalen (US-11). Bara publicerade råd.</summary>
    Task<IReadOnlyList<Advisory>> PublishedAsync(CancellationToken ct = default);
}

public interface IEngineRepository
{
    Task<Engine?> GetAsync(string serialNumber, CancellationToken ct = default);

    /// <summary>
    /// Motorerna bakom en lista råd, i ett anrop. Listvyerna visar motortyp,
    /// segment och slutkund (svar 4, punkt 4) och ska inte hämta dem en rad i
    /// taget – med 1 203 motorer i seeddatan blir det synligt direkt.
    /// </summary>
    Task<IReadOnlyDictionary<string, Engine>> ForSerialsAsync(
        IEnumerable<string> serialNumbers,
        CancellationToken ct = default);
}

public interface IDealerRepository
{
    Task<Dealer?> GetAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Dealer>> AllAsync(CancellationToken ct = default);
}

public interface ITechnicianRepository
{
    Task<Technician?> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>AK-15.4: bara aktiva tekniker hos den egna återförsäljaren.</summary>
    Task<IReadOnlyList<Technician>> ActiveForDealerAsync(Guid dealerId, CancellationToken ct = default);
}

public interface IUserRepository
{
    Task<AppUser?> ByEmailAsync(string email, CancellationToken ct = default);
}

/// <summary>
/// Taket för inloggningsförsök. Raden skapas för den inskickade adressen även
/// när inget konto finns – annars svarar själva låsningen på frågan vilka
/// konton som existerar (se <see cref="LoginAttempt"/>).
/// </summary>
public interface ILoginAttemptRepository
{
    Task<LoginAttempt?> ByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(LoginAttempt attempt, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
