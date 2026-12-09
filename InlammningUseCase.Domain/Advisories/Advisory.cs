using InlammningUseCase.Domain.Common;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;

namespace InlammningUseCase.Domain.Advisories;

/// <summary>
/// Servicerådet. Hela statusmaskinen ligger här: det finns ingen setter på
/// <see cref="Status"/> och ingen endpoint som sätter status direkt. Status är
/// alltid en följd av en handling – publicera, kvittera, tilldela, registrera
/// utfall, återsända, routa om (07, "Statusmaskin").
///
/// De fyra tvingande reglerna:
///   1. Inbokat kräver både datum och tilldelad tekniker  (US-15, AK-15.1/15.2)
///   2. Åtgärdat kräver ett komplett Outcome              (US-08, AK-08.3)
///   3. Återsänt kräver en kommentar                      (US-06, AK-06.3)
///   4. Återsänt är inte terminalt, och omroutningen bevarar händelseloggen
///                                                        (US-16, AK-16.3)
/// </summary>
public class Advisory
{
    /// <summary>AK-02.5: beskrivningen är verkstadens enda underlag (svar 8).</summary>
    public const int MinObservationLength = 20;

    public const string ObservationTooShort =
        "Beskriv vad datan visar, så att teknikern kan agera utan att ringa tillbaka";

    private readonly List<AdvisoryEvent> _events = new();

    private Advisory() { }

    public Guid Id { get; private set; }
    public string EngineSerial { get; private set; } = null!;

    /// <summary>Mottagande verkstad. Härleds ur motorn (AK-04.1), åsidosätts bara med orsak (AK-04.3).</summary>
    public Guid DealerId { get; private set; }

    public Guid CreatedByAnalyst { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public string SignalType { get; private set; } = null!;
    public AdvisoryType AdvisoryType { get; private set; }
    public Priority Priority { get; private set; }

    /// <summary>Härlett ur prioritet och publiceringstid. Sätts vid publicering, aldrig av användaren.</summary>
    public DateTimeOffset? DueDate { get; private set; }

    public string Observation { get; private set; } = null!;

    /// <summary>Vår utökning, inte ett av kundens obligatoriska fält (AK-02.7).</summary>
    public string? RecommendedAction { get; private set; }

    public Guid? AssignedTechnicianId { get; private set; }
    public DateTimeOffset? ScheduledDate { get; private set; }

    /// <summary>Chefens kommentar vid retur (svar 2). Krävs för Återsänt.</summary>
    public string? ReturnComment { get; private set; }

    /// <summary>AK-16.6: antal returer, så att felaktig verkstadskoppling i grunddata går att hitta.</summary>
    public int ReturnCount { get; private set; }

    public AdvisoryStatus Status { get; private set; }
    public Outcome? Outcome { get; private set; }
    public IReadOnlyList<AdvisoryEvent> Events => _events.AsReadOnly();

    /// <summary>
    /// UC-1. Rådet skapas som <see cref="AdvisoryStatus.Utkast"/> och syns
    /// inte i någon inkorg förrän det publiceras (AK-02.8).
    /// </summary>
    public static Advisory Create(
        Engine engine,
        Guid analystId,
        string signalType,
        AdvisoryType advisoryType,
        Priority priority,
        string observation,
        string? recommendedAction,
        DateTimeOffset now,
        Guid? overrideDealerId = null,
        string? overrideReason = null)
    {
        ArgumentNullException.ThrowIfNull(engine);

        if (!Enum.IsDefined(advisoryType))
            throw new DomainException("Välj rådtyp: Kontroll, Byte eller Justering");

        if (!Enum.IsDefined(priority))
            throw new DomainException("Välj prioritet: Låg, Medel eller Hög");

        if (string.IsNullOrWhiteSpace(signalType))
            throw new DomainException("Ange signaltyp");

        if (observation is null || observation.Trim().Length < MinObservationLength)
            throw new DomainException(ObservationTooShort);

        // AK-04.3: att skicka rådet till någon annan än motorns verkstad kräver en orsak.
        if (overrideDealerId.HasValue && string.IsNullOrWhiteSpace(overrideReason))
            throw new DomainException("Ange orsak när rådet skickas till en annan verkstad än motorns");

        var advisory = new Advisory
        {
            Id = Guid.NewGuid(),
            EngineSerial = engine.SerialNumber,
            DealerId = overrideDealerId ?? engine.DealerId,
            CreatedByAnalyst = analystId,
            CreatedAt = now,
            SignalType = signalType.Trim(),
            AdvisoryType = advisoryType,
            Priority = priority,
            Observation = observation.Trim(),
            RecommendedAction = string.IsNullOrWhiteSpace(recommendedAction) ? null : recommendedAction.Trim(),
            Status = AdvisoryStatus.Utkast
        };

        advisory.Log(AdvisoryEventType.Skapat, analystId, now,
            $"Råd skapat på motor {engine.SerialNumber}, {advisoryType}, prioritet {priority}");

        if (overrideDealerId.HasValue)
        {
            advisory.Log(AdvisoryEventType.MottagareÅsidosatt, analystId, now,
                $"Föreslagen mottagare {engine.DealerId}, vald mottagare {overrideDealerId.Value}. Orsak: {overrideReason!.Trim()}");
        }

        return advisory;
    }

    /// <summary>UC-1: publiceringen sätter förfallodatumet och routar rådet till verkstadens inkorg.</summary>
    public void Publish(Guid analystId, DateTimeOffset now)
    {
        RequireStatus(AdvisoryStatus.Utkast, "publiceras");

        if (Observation.Trim().Length < MinObservationLength)
            throw new DomainException(ObservationTooShort);

        PublishedAt = now;
        DueDate = DueDatePolicy.DueDateFor(Priority, now);
        Status = AdvisoryStatus.Nytt;

        Log(AdvisoryEventType.Publicerat, analystId, now,
            $"Publicerat till verkstad {DealerId}, förfallodatum {DueDate:yyyy-MM-dd HH:mm}");
    }

    /// <summary>UC-2, AK-06.1.</summary>
    public void Acknowledge(Guid actorId, DateTimeOffset now)
    {
        RequireStatus(AdvisoryStatus.Nytt, "kvitteras");

        Status = AdvisoryStatus.Mottaget;
        Log(AdvisoryEventType.Kvitterat, actorId, now, "Kvitterat mottaget av verkstaden");
    }

    /// <summary>
    /// UC-3, regel 1. Tar tekniker och datum i samma anrop, eftersom
    /// <see cref="AdvisoryStatus.Inbokat"/> kräver båda – två separata anrop
    /// hade gjort ett halvtillstånd möjligt.
    /// </summary>
    public void Assign(Technician? technician, DateTimeOffset? scheduledDate, Guid actorId, DateTimeOffset now)
    {
        if (Status is not (AdvisoryStatus.Mottaget or AdvisoryStatus.Inbokat))
            throw new DomainException($"Ett råd med status {Status} kan inte bokas in");

        if (technician is null)
            throw new DomainException("Ett inbokat råd måste ha en tilldelad tekniker");

        if (scheduledDate is null)
            throw new DomainException("Ange datum för besöket");

        // MB-3: tilldelning över verkstadsgräns nekas i domänen, inte bara i endpointen.
        if (technician.DealerId != DealerId)
            throw new DomainForbiddenException("Teknikern hör till en annan återförsäljare än rådet");

        if (!technician.Active)
            throw new DomainException("Teknikern är inte aktiv");

        var previousTechnicianId = AssignedTechnicianId;

        AssignedTechnicianId = technician.Id;
        ScheduledDate = scheduledDate;
        Status = AdvisoryStatus.Inbokat;

        if (previousTechnicianId is null)
        {
            Log(AdvisoryEventType.Tilldelat, actorId, now,
                $"Tilldelad: {technician.Name}, besök {scheduledDate:yyyy-MM-dd}");
        }
        else
        {
            // AK-15.6: både den gamla och den nya teknikern ska stå i loggen.
            Log(AdvisoryEventType.Omtilldelat, actorId, now,
                $"Omtilldelad från tekniker {previousTechnicianId} till {technician.Name}, besök {scheduledDate:yyyy-MM-dd}");
        }
    }

    /// <summary>
    /// UC-4, regel 2. Utfallet är enda vägen till <see cref="AdvisoryStatus.Åtgärdat"/>
    /// – det är det som stänger MB-4.
    /// </summary>
    public void RegisterOutcome(Outcome outcome, Guid actorId, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(outcome);

        // MB-5: ett andra utfall skriver inte över det första. Kontrollen ligger
        // före statuskontrollen, så att ett andra försök blir 409 och inte 400 –
        // det är en krock med något som redan finns, inte en felaktig övergång.
        if (Outcome is not null)
            throw new DomainConflictException("Rådet har redan ett registrerat utfall");

        RequireStatus(AdvisoryStatus.Inbokat, "få ett utfall");

        // MB-5: bara den tilldelade teknikern rapporterar på uppdraget.
        if (outcome.RegisteredBy != AssignedTechnicianId)
            throw new DomainForbiddenException("Bara den tilldelade teknikern kan registrera utfallet");

        outcome.AttachTo(Id);
        Outcome = outcome;
        Status = AdvisoryStatus.Åtgärdat;

        Log(AdvisoryEventType.UtfallRegistrerat, actorId, now,
            $"Utfall {outcome.Result}, {outcome.TimeSpent.TotalHours:0.##} h: {outcome.WorkPerformed}");
    }

    /// <summary>
    /// UC-5, regel 3. Returen går tillbaka till analytikern med en kommentar
    /// (svar 2) – rådet stängs inte.
    /// </summary>
    public void Return(string? comment, Guid actorId, DateTimeOffset now)
    {
        if (Status is not (AdvisoryStatus.Nytt or AdvisoryStatus.Mottaget or AdvisoryStatus.Inbokat))
            throw new DomainException($"Ett råd med status {Status} kan inte återsändas");

        if (string.IsNullOrWhiteSpace(comment))
            throw new DomainException("Ange en kommentar om varför rådet skickas tillbaka");

        var previousTechnicianId = AssignedTechnicianId;

        ReturnComment = comment.Trim();
        ReturnCount++;
        // AK-06.5: tilldelningen tas bort, teknikern ser rådet försvinna ur Mina uppdrag.
        AssignedTechnicianId = null;
        ScheduledDate = null;
        Status = AdvisoryStatus.Återsänt;

        var tail = previousTechnicianId is null
            ? string.Empty
            : $" Tilldelningen till tekniker {previousTechnicianId} togs bort.";

        Log(AdvisoryEventType.Återsänt, actorId, now,
            $"Återsänt från verkstad {DealerId} med kommentar: {ReturnComment}{tail}");
    }

    /// <summary>
    /// US-16, regel 4. Samma råd byter adress – <see cref="Id"/> och hela
    /// händelseloggen står kvar (AK-16.3), och både tidigare mottagare,
    /// returkommentar och ny mottagare finns i loggen (AK-16.4).
    /// </summary>
    public void Reroute(Guid newDealerId, Guid actorId, DateTimeOffset now)
    {
        RequireStatus(AdvisoryStatus.Återsänt, "routas om");

        var previousDealerId = DealerId;
        var comment = ReturnComment;

        DealerId = newDealerId;
        ReturnComment = null;
        Status = AdvisoryStatus.Nytt;
        PublishedAt = now;
        DueDate = DueDatePolicy.DueDateFor(Priority, now);

        Log(AdvisoryEventType.Omroutat, actorId, now,
            $"Omroutat från verkstad {previousDealerId} till {newDealerId}. Returkommentar: {comment}");
    }

    /// <summary>
    /// AK-05.3: <b>försenat betyder att det härledda förfallodatumet har
    /// passerat utan att ett utfall är registrerat</b>. Varken kvittens eller
    /// inbokning gör ett råd icke-försenat – bara ett utfall gör det. Ett
    /// <c>Utkast</c> har inget förfallodatum och kan därför inte vara försenat.
    /// </summary>
    public bool IsOverdue(DateTimeOffset now)
        => DueDate.HasValue
           && Outcome is null
           && now > DueDate.Value;

    private void RequireStatus(AdvisoryStatus expected, string action)
    {
        if (Status != expected)
            throw new DomainException($"Ett råd med status {Status} kan inte {action} – kräver {expected}");
    }

    private void Log(AdvisoryEventType type, Guid actorId, DateTimeOffset now, string payload)
        => _events.Add(new AdvisoryEvent(Id, type, actorId, now, payload));
}
