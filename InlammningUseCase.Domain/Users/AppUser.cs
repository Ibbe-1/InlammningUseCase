namespace InlammningUseCase.Domain.Users;

/// <summary>
/// Konto i applikationen (NFR-5: egen inloggning, ingen katalog). Rollen och
/// kopplingen till verkstad eller tekniker hör till kontot och hamnar som
/// claims i token – aldrig som parametrar i anropet.
/// </summary>
public class AppUser
{
    private AppUser() { }

    public AppUser(Guid id, string email, string displayName, string passwordHash, UserRole role,
        Guid? dealerId = null, Guid? technicianId = null, string? region = null)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        Role = role;
        DealerId = dealerId;
        TechnicianId = technicianId;
        Region = region;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }

    /// <summary>Satt för Verkstadschef och Tekniker.</summary>
    public Guid? DealerId { get; private set; }

    /// <summary>Satt för Tekniker.</summary>
    public Guid? TechnicianId { get; private set; }

    /// <summary>
    /// Satt för Regionkontor och styr radfiltret på <c>Dealer.Region</c> (06).
    /// Null betyder hela nätverket.
    /// </summary>
    public string? Region { get; private set; }
}
