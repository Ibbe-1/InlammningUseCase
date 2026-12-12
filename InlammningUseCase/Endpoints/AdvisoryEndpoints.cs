using InlammningUseCase.Api.Contracts;
using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.UseCases;

namespace InlammningUseCase.Api.Endpoints;

/// <summary>
/// API-ytan ur [06](../../docs/06-teknisk-plan.md#api-utvalda-endpoints).
///
/// Två saker som är avsiktliga och lätta att råka bygga bort:
///   • Det finns ingen <c>PATCH /status</c>. Status är alltid en följd av en
///     handling, aldrig ett värde någon sätter.
///   • Det finns ingen <c>PUT</c> eller <c>DELETE</c> på utfall eller
///     händelser. Rättelser är nya händelser (MB-5, MB-7, AK-14.2).
/// </summary>
public static class AdvisoryEndpoints
{
    public static void MapAdvisoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/advisories").RequireAuthorization();

        // UC-1, US-01/US-02. MB-1: en verkstadschef som försöker får 403 av rollkravet.
        group.MapPost("/", async (CreateAdvisoryRequest request, CreateAdvisory useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(
                    new CreateAdvisoryCommand(
                        request.EngineSerial,
                        request.SignalType,
                        request.AdvisoryType,
                        request.Priority,
                        request.Observation,
                        request.RecommendedAction,
                        request.OverrideDealerId,
                        request.OverrideReason),
                    ct);

                return Results.Created($"/api/advisories/{advisory.Id}", advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker"));

        // UC-1, publiceringssteget: routing och förfallodatum.
        group.MapPost("/{id:guid}/publish", async (Guid id, PublishAdvisory useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id, ct);
                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker"));

        // Analytikerns egna råd, inklusive de återsända som väntar på omroutning (AK-16.1).
        group.MapGet("/mine", async (AdvisoryQueries queries, IEngineRepository engines, IClock clock, CancellationToken ct) =>
            {
                var rows = await queries.MyAdvisoriesAsync(ct);
                return Results.Ok(await rows.ToResponsesAsync(engines, clock.Now, ct));
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker"));

        // UC-2, US-05. Radfiltret ligger i AdvisoryQueries, inte i vyn.
        group.MapGet("/inbox", async (AdvisoryQueries queries, IEngineRepository engines, IClock clock, CancellationToken ct) =>
            {
                var rows = await queries.DealerInboxAsync(ct);
                return Results.Ok(await rows.ToResponsesAsync(engines, clock.Now, ct));
            })
            .RequireAuthorization(policy => policy.RequireRole("Verkstadschef"));

        // UC-2/UC-7. Radfiltret gäller även när ID:t är känt (AK-13.2, AK-13.3).
        group.MapGet("/{id:guid}", async (Guid id, AdvisoryQueries queries, IEngineRepository engines, IClock clock, CancellationToken ct) =>
        {
            var advisory = await queries.GetAsync(id, ct);
            var engine = await engines.GetAsync(advisory.EngineSerial, ct);
            return Results.Ok(advisory.ToResponse(clock.Now, engine));
        });

        // UC-7, US-14. Bara läsning: ingen PUT, ingen DELETE.
        group.MapGet("/{id:guid}/events", async (Guid id, AdvisoryQueries queries, CancellationToken ct) =>
        {
            var events = await queries.EventsAsync(id, ct);
            return Results.Ok(events.Select(e => e.ToResponse()));
        });

        // UC-2, AK-06.1.
        group.MapPost("/{id:guid}/acknowledge", async (Guid id, AcknowledgeAdvisory useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id, ct);
                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Verkstadschef"));

        // UC-3, US-15. MB-3: tekniker hos annan verkstad nekas med 403 och oförändrad status.
        group.MapPost("/{id:guid}/assign", async (Guid id, AssignRequest request, AssignTechnician useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id, request.TechnicianId, request.ScheduledDate, ct);
                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Verkstadschef"));

        // UC-5, US-06. MB-5: teknikern får inte återsända – det är chefens beslut.
        group.MapPost("/{id:guid}/return", async (Guid id, ReturnRequest request, ReturnAdvisory useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id, request.Comment, ct);
                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Verkstadschef"));

        // US-16, UC-1 A5. AK-16.5: verkstadschefen får inte routa om.
        group.MapPost("/{id:guid}/reroute", async (Guid id, RerouteRequest request, RerouteAdvisory useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id, request.DealerId, ct);
                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker", "Regionkontor"));

        // UC-4, US-08. Enda vägen till Åtgärdat.
        group.MapPost("/{id:guid}/outcome", async (Guid id, OutcomeRequest request, RegisterOutcome useCase, IClock clock, CancellationToken ct) =>
            {
                var advisory = await useCase.ExecuteAsync(id,
                    new RegisterOutcomeCommand(request.Result, request.WorkPerformed, TimeSpan.FromHours(request.Hours)), ct);

                return Results.Ok(advisory.ToResponse(clock.Now));
            })
            .RequireAuthorization(policy => policy.RequireRole("Tekniker"));
    }
}
