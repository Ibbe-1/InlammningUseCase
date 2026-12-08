using InlammningUseCase.Application.Common;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Api.Common;

/// <summary>
/// Översätter domänens undantag till HTTP. Mappningen ligger på ett ställe, så
/// att en ny endpoint inte kan hitta på sin egen tolkning:
///
///   DomainForbiddenException → 403 med <b>tom svarskropp</b> (AK-13.2, MB-2)
///   DomainConflictException  → 409 (andra utfallet på samma råd, MB-5)
///   DomainException          → 400 med affärsregelns eget meddelande
///   NotFoundException        → 404
/// </summary>
public sealed class DomainExceptionMiddleware(RequestDelegate next, ILogger<DomainExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainForbiddenException ex)
        {
            logger.LogInformation("Nekat: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            // Ingen svarskropp: inte motormodell, inte kundnamn, inte ens i ett felmeddelande.
        }
        catch (DomainConflictException ex)
        {
            await WriteProblem(context, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteProblem(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (NotFoundException ex)
        {
            await WriteProblem(context, StatusCodes.Status404NotFound, ex.Message);
        }
    }

    private static async Task WriteProblem(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
}

public static class DomainExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseDomainExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<DomainExceptionMiddleware>();
}
