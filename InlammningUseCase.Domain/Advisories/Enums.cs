namespace InlammningUseCase.Domain.Advisories;

/// <summary>
/// Statusflödet: Utkast → Nytt → Mottaget → Inbokat → Åtgärdat, med Återsänt
/// som sidoutgång (AK-06.2). Återsänt är inte terminalt – rådet kan routas om
/// till Nytt igen (US-16).
/// </summary>
public enum AdvisoryStatus
{
    Utkast = 1,
    Nytt = 2,
    Mottaget = 3,
    Inbokat = 4,
    Åtgärdat = 5,
    Återsänt = 6
}

/// <summary>Kundens prioritetsskala (svar 5). Styr förfallodatumet.</summary>
public enum Priority
{
    Låg = 1,
    Medel = 2,
    Hög = 3
}

/// <summary>Rådets typ (svar 4). Obligatorisk, och rapportdimension i US-11.</summary>
public enum AdvisoryType
{
    Kontroll = 1,
    Byte = 2,
    Justering = 3
}

/// <summary>
/// Utfallets tre värden (svar 6). <see cref="KundeInteUtföra"/> ligger utanför
/// träffsäkerhetens nämnare – raden innehåller ingen bedömning av signalen.
/// </summary>
public enum OutcomeResult
{
    FelBekräftat = 1,
    IngetFelHittat = 2,
    KundeInteUtföra = 3
}

/// <summary>Händelsetyper i den append-only-logg som US-14 kräver.</summary>
public enum AdvisoryEventType
{
    Skapat = 1,
    Publicerat = 2,
    Kvitterat = 3,
    Tilldelat = 4,
    Omtilldelat = 5,
    UtfallRegistrerat = 6,
    Återsänt = 7,
    Omroutat = 8,
    MottagareÅsidosatt = 9
}
