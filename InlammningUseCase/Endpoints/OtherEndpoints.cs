using InlammningUseCase.Api.Contracts;
using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.UseCases;

namespace InlammningUseCase.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        // NFR-5: egen inloggning, token med roll-claims. Taket för antalet
        // försök ligger i LoginUser – 429 och inte 401, så att klienten kan
        // säga "för många försök" i stället för att låta användaren skriva
        // rätt lösenord om och om igen.
        app.MapPost("/api/auth/login", async (LoginRequest request, LoginUser useCase, HttpContext context, CancellationToken ct) =>
        {
            var svar = await useCase.ExecuteAsync(request.Email, request.Password, ct);

            if (svar.Utfall == LoginUtfall.ForMangaForsok)
            {
                var sekunder = Math.Max(1, (int)Math.Ceiling(svar.ÅterstårAvLåsning.TotalSeconds));

                // Retry-After är det maskinläsbara svaret på samma fråga som
                // texten nedan ställer. En klient som gör om försöket ska
                // kunna veta när, utan att läsa svenska.
                context.Response.Headers.RetryAfter = sekunder.ToString();

                return Results.Json(
                    new { error = $"För många misslyckade inloggningsförsök. Försök igen om {Math.Ceiling(sekunder / 60.0)} minuter." },
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            if (svar.Utfall == LoginUtfall.FelUppgifter || svar.Resultat is null)
                return Results.Unauthorized();

            var result = svar.Resultat;

            return Results.Ok(new LoginResponse(
                result.Token,
                result.ExpiresAt,
                result.Email,
                result.DisplayName,
                result.Role.ToString(),
                result.DealerId,
                result.TechnicianId));
        });

        app.MapGet("/api/auth/me", (ICurrentUser user) => Results.Ok(new
            {
                id = user.Id,
                role = user.Role.ToString(),
                dealerId = user.DealerId,
                technicianId = user.TechnicianId,
                region = user.Region
            }))
            .RequireAuthorization();
    }
}

public static class ReferenceEndpoints
{
    public static void MapReferenceEndpoints(this IEndpointRouteBuilder app)
    {
        // AK-01.1 och AK-01.2: uppslaget som fyller formuläret, eller säger att motorn inte finns.
        app.MapGet("/api/engines/{serial}", async (string serial, IEngineRepository engines, IDealerRepository dealers, CancellationToken ct) =>
            {
                var engine = await engines.GetAsync(serial, ct);

                if (engine is null)
                    return Results.NotFound(new { error = "Serienumret finns inte bland registrerade motorer" });

                var dealer = await dealers.GetAsync(engine.DealerId, ct);

                return Results.Ok(new
                {
                    engine = engine.ToResponse(),
                    dealerName = dealer?.Name,
                    dealerRegion = dealer?.Region
                });
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker", "Regionkontor"));

        // Mottagarlista för omroutning (US-16).
        app.MapGet("/api/dealers", async (IDealerRepository dealers, CancellationToken ct) =>
            {
                var rows = await dealers.AllAsync(ct);
                return Results.Ok(rows.Select(d => new { d.Id, d.Name, d.Region, d.Country }));
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker", "Regionkontor"));

        // AK-15.4: bara aktiva tekniker hos den egna återförsäljaren.
        app.MapGet("/api/technicians", async (AdvisoryQueries queries, CancellationToken ct) =>
            {
                var rows = await queries.MyTechniciansAsync(ct);
                return Results.Ok(rows.Select(t => new { t.Id, t.Name, t.Certifications }));
            })
            .RequireAuthorization(policy => policy.RequireRole("Verkstadschef"));

        // UC-4: teknikerns egna uppdrag (AK-15.5).
        app.MapGet("/api/technicians/me/jobs", async (AdvisoryQueries queries, IEngineRepository engines, IClock clock, CancellationToken ct) =>
            {
                var rows = await queries.TechnicianJobsAsync(ct);
                return Results.Ok(await rows.ToResponsesAsync(engines, clock.Now, ct));
            })
            .RequireAuthorization(policy => policy.RequireRole("Tekniker"));
    }
}

public static class AnalyticsEndpoints
{
    public static void MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        // UC-6, US-11: kundens två nyckeltal. Andel råd med utfall står först.
        app.MapGet("/api/analytics/accuracy", async (AnalyticsQueries queries, bool? bySignalType, CancellationToken ct) =>
            {
                var summary = await queries.AccuracyAsync(bySignalType ?? false, ct);
                return Results.Ok(summary);
            })
            .RequireAuthorization(policy => policy.RequireRole("Analytiker", "Regionkontor"));

        // MB-6: nätverksjämförelsen är regionkontorets vy, inte verkstadens.
        app.MapGet("/api/analytics/dealer-response", async (AnalyticsQueries queries, CancellationToken ct) =>
            {
                var rows = await queries.DealerResponseAsync(ct);
                return Results.Ok(rows);
            })
            .RequireAuthorization(policy => policy.RequireRole("Regionkontor"));
    }
}
