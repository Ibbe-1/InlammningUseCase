namespace InlammningUseCase.Api.Common;

/// <summary>
/// Svarshuvuden som webbläsaren behöver för att skydda användaren. De saknades
/// helt tills curl-genomgången i docs/sakerhet frågade efter dem – ingen av
/// dem syns i gränssnittet, och ingenting går sönder utan dem, vilket är
/// precis därför de glöms bort.
///
/// Innehållspolicyn är stram för att den kan vara det: appen laddar ingenting
/// utifrån. Klienten bygger till en egen skriptfil och en egen stilmall, och
/// det finns inga inline-stilar i koden – därför behövs varken
/// <c>unsafe-inline</c> eller <c>unsafe-eval</c>.
/// </summary>
public static class SecurityHeaders
{
    private const string Policy =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self'; " +
        "img-src 'self' data:; " +
        "font-src 'self'; " +
        "connect-src 'self'; " +
        "form-action 'self'; " +
        "base-uri 'self'; " +
        "object-src 'none'; " +
        "frame-ancestors 'none'";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        => app.Use(async (context, next) =>
        {
            var huvuden = context.Response.Headers;

            // Utan nosniff kan en uppladdad eller felmärkt fil tolkas som
            // skript av webbläsaren, oavsett vad vi sa att den var.
            huvuden["X-Content-Type-Options"] = "nosniff";

            // frame-ancestors gör samma sak för moderna webbläsare, men
            // X-Frame-Options är det äldre huvudet som fortfarande läses.
            huvuden["X-Frame-Options"] = "DENY";

            // Serviceråden har råd-ID i adressen. Utan det här följer de med
            // som Referer till varje extern länk någon klickar på.
            huvuden["Referrer-Policy"] = "no-referrer";

            huvuden["Content-Security-Policy"] = Policy;

            await next();
        });
}
