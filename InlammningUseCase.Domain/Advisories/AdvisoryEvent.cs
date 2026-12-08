namespace InlammningUseCase.Domain.Advisories;

/// <summary>
/// En rad i händelseloggen. Append-only: ingen setter, ingen uppdatering och
/// ingen PUT/DELETE i API:t (AK-14.2). En rättelse är en ny händelse (AK-14.3).
/// </summary>
public class AdvisoryEvent
{
    private AdvisoryEvent() { }

    internal AdvisoryEvent(Guid advisoryId, AdvisoryEventType eventType, Guid actorId, DateTimeOffset timestamp, string payload)
    {
        Id = Guid.NewGuid();
        AdvisoryId = advisoryId;
        EventType = eventType;
        ActorId = actorId;
        Timestamp = timestamp;
        Payload = payload;
    }

    public Guid Id { get; private set; }
    public Guid AdvisoryId { get; private set; }
    public AdvisoryEventType EventType { get; private set; }
    public Guid ActorId { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }
    public string Payload { get; private set; } = string.Empty;
}
