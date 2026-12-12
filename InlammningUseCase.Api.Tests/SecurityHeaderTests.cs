using FluentAssertions;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Svarshuvudena som curl-genomgången i docs/sakerhet saknade. De har tester av
/// en enkel anledning: ingenting går sönder utan dem. Ett huvud som försvinner
/// i en refaktorering märks aldrig i gränssnittet, och det är precis därför de
/// saknades från början.
/// </summary>
public class SecurityHeaderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData("Referrer-Policy", "no-referrer")]
    public async Task Svaret_bar_sakerhetshuvudena(string huvud, string värde)
    {
        var client = factory.CreateClient();

        var svar = await client.GetAsync("/api/health");

        svar.Headers.TryGetValues(huvud, out var värden).Should().BeTrue($"{huvud} ska finnas");
        värden!.Should().Contain(värde);
    }

    [Fact]
    public async Task Innehallspolicyn_tillater_ingenting_utifran()
    {
        var client = factory.CreateClient();

        var svar = await client.GetAsync("/api/health");

        svar.Headers.TryGetValues("Content-Security-Policy", out var värden).Should().BeTrue();
        var policy = string.Join(' ', värden!);

        policy.Should().Contain("default-src 'self'");
        policy.Should().Contain("frame-ancestors 'none'");
        policy.Should().Contain("object-src 'none'");

        // Klienten bygger till en egen skriptfil och en egen stilmall, och det
        // finns inga inline-stilar i koden. Dyker någon av de här upp är det
        // för att någon lagt in en inline-stil och löst symptomet i stället.
        policy.Should().NotContain("unsafe-inline");
        policy.Should().NotContain("unsafe-eval");
    }

    [Fact]
    public async Task Servern_presenterar_sig_inte()
    {
        var client = factory.CreateClient();

        var svar = await client.GetAsync("/api/health");

        // WebApplicationFactory går inte genom Kestrel, så huvudet kan inte
        // finnas här oavsett – men om det någon gång dyker upp är det ett
        // fynd, och då ska testet säga det.
        svar.Headers.Server.Should().BeEmpty();
    }
}
