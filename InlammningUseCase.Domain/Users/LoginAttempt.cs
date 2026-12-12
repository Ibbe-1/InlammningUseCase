namespace InlammningUseCase.Domain.Users;

/// <summary>
/// Tak för inloggningsförsök (vecka 4, Övning 13). Utan ett tak är ett
/// lösenord bara en fråga om hur många gissningar någon orkar skicka, och
/// NFR-5 säger att inloggningen är vårt eget ansvar – ingen katalog gör det
/// här åt oss.
///
/// Räkningen sker på den <b>inskickade</b> e-postadressen, inte på ett hittat
/// konto. Skillnaden är viktig: om bara riktiga konton kunde låsas skulle
/// låsningen i sig svara på frågan vilka konton som finns, och då hade vi
/// bytt ut ett problem mot ett annat.
/// </summary>
public class LoginAttempt
{
    /// <summary>Fem försök. Lågt nog att bita, högt nog att rymma felstavningar.</summary>
    public const int MaxFörsök = 5;

    /// <summary>Låsningens längd. Lång nog att göra gissning meningslös.</summary>
    public static readonly TimeSpan Låstid = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Så länge lever en miss. Den som skriver fel i dag och fel igen om en
    /// timme är inte mitt i ett angrepp.
    /// </summary>
    public static readonly TimeSpan Fönster = TimeSpan.FromMinutes(15);

    private LoginAttempt() { }

    public LoginAttempt(string email)
    {
        Email = email;
    }

    public string Email { get; private set; } = null!;
    public int Missar { get; private set; }
    public DateTimeOffset? SenasteMissen { get; private set; }
    public DateTimeOffset? LåstTill { get; private set; }

    public bool ÄrLåst(DateTimeOffset nu) => LåstTill is not null && LåstTill > nu;

    /// <summary>Hur länge till, avrundat uppåt – svaret ska inte vara "0 sekunder".</summary>
    public TimeSpan ÅterstårAvLåsning(DateTimeOffset nu)
        => ÄrLåst(nu) ? LåstTill!.Value - nu : TimeSpan.Zero;

    /// <summary>
    /// Registrerar en misslyckad inloggning och låser kontot när taket nås.
    /// Räknaren nollställs när låsningen slår till: nästa låsning ska kräva
    /// lika många nya försök, inte ett enda.
    /// </summary>
    public void RegistreraMiss(DateTimeOffset nu)
    {
        // En miss utanför fönstret börjar om. Annars summeras felstavningar
        // över en hel dag ihop till en låsning som ingen förstår.
        var inomFönstret = SenasteMissen is not null && nu - SenasteMissen.Value <= Fönster;

        Missar = inomFönstret ? Missar + 1 : 1;
        SenasteMissen = nu;

        if (Missar < MaxFörsök)
            return;

        LåstTill = nu + Låstid;
        Missar = 0;
    }

    /// <summary>
    /// En lyckad inloggning nollställer allt. Den som kan sitt lösenord ska
    /// inte bära med sig gamla felstavningar.
    /// </summary>
    public void Nollställ()
    {
        Missar = 0;
        SenasteMissen = null;
        LåstTill = null;
    }
}
