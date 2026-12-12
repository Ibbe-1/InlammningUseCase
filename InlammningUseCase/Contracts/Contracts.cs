using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Engines;

namespace InlammningUseCase.Api.Contracts;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(
    string Token,
    DateTimeOffset ExpiresAt,
    string Email,
    string DisplayName,
    string Role,
    Guid? DealerId,
    Guid? TechnicianId);

/// <summary>
/// UC-1. Förfallodatum finns medvetet inte med: det följer av prioriteten
/// (AK-02.4) och är därför inget inmatningsfält.
/// </summary>
public sealed record CreateAdvisoryRequest(
    string EngineSerial,
    string SignalType,
    AdvisoryType AdvisoryType,
    Priority Priority,
    string Observation,
    string? RecommendedAction = null,
    Guid? OverrideDealerId = null,
    string? OverrideReason = null);

/// <summary>UC-3: tekniker och datum i samma anrop, aldrig i två.</summary>
public sealed record AssignRequest(Guid? TechnicianId, DateTimeOffset? ScheduledDate);

public sealed record ReturnRequest(string? Comment);

public sealed record RerouteRequest(Guid DealerId);

/// <summary>UC-4, svar 6: tre obligatoriska uppgifter, inget artikelnummer.</summary>
public sealed record OutcomeRequest(OutcomeResult Result, string WorkPerformed, double Hours);

public sealed record OutcomeResponse(
    string Result,
    string WorkPerformed,
    double Hours,
    Guid RegisteredBy,
    DateTimeOffset RegisteredAt);

public sealed record AdvisoryEventResponse(
    string EventType,
    Guid ActorId,
    DateTimeOffset Timestamp,
    string Payload);

public sealed record EngineResponse(
    string SerialNumber,
    string Model,
    string Segment,
    int OperatingHours,
    string CustomerId,
    Guid DealerId);

public sealed record AdvisoryResponse(
    Guid Id,
    string EngineSerial,
    Guid DealerId,
    string Status,
    string Priority,
    string AdvisoryType,
    string SignalType,
    string Observation,
    string? RecommendedAction,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PublishedAt,
    DateTimeOffset? DueDate,
    bool IsOverdue,
    Guid? AssignedTechnicianId,
    DateTimeOffset? ScheduledDate,
    string? ReturnComment,
    int ReturnCount,
    OutcomeResponse? Outcome,
    EngineResponse? Engine);

public static class ContractMapping
{
    public static AdvisoryResponse ToResponse(this Advisory advisory, DateTimeOffset now, Engine? engine = null)
        => new(
            advisory.Id,
            advisory.EngineSerial,
            advisory.DealerId,
            advisory.Status.ToString(),
            advisory.Priority.ToString(),
            advisory.AdvisoryType.ToString(),
            advisory.SignalType,
            advisory.Observation,
            advisory.RecommendedAction,
            advisory.CreatedAt,
            advisory.PublishedAt,
            advisory.DueDate,
            advisory.IsOverdue(now),
            advisory.AssignedTechnicianId,
            advisory.ScheduledDate,
            advisory.ReturnComment,
            advisory.ReturnCount,
            advisory.Outcome?.ToResponse(),
            engine?.ToResponse());

    /// <summary>
    /// En lista råd med sina motorer, i ett databasanrop i stället för ett per
    /// rad. Listvyerna behöver motortyp, segment och slutkund – det är punkt 4
    /// i kundens fältlista, och det verkstaden faktiskt får se (svar 8).
    /// </summary>
    public static async Task<IReadOnlyList<AdvisoryResponse>> ToResponsesAsync(
        this IReadOnlyList<Advisory> advisories,
        IEngineRepository engines,
        DateTimeOffset now,
        CancellationToken ct = default)
    {
        var motorer = await engines.ForSerialsAsync(advisories.Select(a => a.EngineSerial), ct);

        return advisories
            .Select(a => a.ToResponse(now, motorer.GetValueOrDefault(a.EngineSerial)))
            .ToList();
    }

    public static OutcomeResponse ToResponse(this Outcome outcome)
        => new(outcome.Result.ToString(), outcome.WorkPerformed, outcome.TimeSpent.TotalHours,
            outcome.RegisteredBy, outcome.RegisteredAt);

    public static AdvisoryEventResponse ToResponse(this AdvisoryEvent e)
        => new(e.EventType.ToString(), e.ActorId, e.Timestamp, e.Payload);

    public static EngineResponse ToResponse(this Engine engine)
        => new(engine.SerialNumber, engine.Model, engine.Segment.ToString(), engine.OperatingHours,
            engine.CustomerId, engine.DealerId);
}
