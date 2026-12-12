using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Taket för inloggningsförsök genom API-ytan. Egen klass, alltså egen
/// <see cref="ApiFactory"/> och egen databas – de här testerna låser konton
/// med flit, och ett låst konto i en delad databas hade fått andra tester att
/// falla av fel anledning.
/// </summary>
public class LoginThrottleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Femte_felaktiga_forsoket_ger_429_och_inte_401()
    {
        var client = factory.CreateClient();
        const string epost = "chef.stockholm@hamnverkstaden.example";

        for (var försök = 1; försök < LoginAttempt.MaxFörsök; försök++)
        {
            var svar = await Fel(client, epost);
            svar.StatusCode.Should().Be(HttpStatusCode.Unauthorized, $"försök {försök} ligger under taket");
        }

        var sista = await Fel(client, epost);

        sista.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        sista.Headers.RetryAfter.Should().NotBeNull("en klient ska kunna läsa när den får försöka igen");
    }

    /// <summary>
    /// Det här är poängen med hela taket: när det slagit till hjälper det inte
    /// att kunna lösenordet. Annars vore det bara en fördröjning.
    /// </summary>
    [Fact]
    public async Task Ratt_losenord_slapper_inte_igenom_ett_last_konto()
    {
        var client = factory.CreateClient();
        const string epost = "chef.hamburg@nordsee-motoren.example";

        for (var försök = 0; försök < LoginAttempt.MaxFörsök; försök++)
            await Fel(client, epost);

        var medRättLösenord = await client.PostAsJsonAsync("/api/auth/login",
            new { email = epost, password = "Demo!1234" });

        medRättLösenord.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    /// <summary>
    /// Kunde bara riktiga konton låsas skulle låsningen i sig svara på frågan
    /// vilka konton som finns – och då hade vi bytt ut ett problem mot ett
    /// annat.
    /// </summary>
    [Fact]
    public async Task Taket_galler_ocksa_adresser_utan_konto()
    {
        var client = factory.CreateClient();
        const string epost = "finns.inte@volvopenta.example";

        for (var försök = 1; försök < LoginAttempt.MaxFörsök; försök++)
            (await Fel(client, epost)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await Fel(client, epost)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task En_lyckad_inloggning_nollstaller_rakningen()
    {
        var client = factory.CreateClient();
        const string epost = "tomas@nordmarin.example";

        for (var försök = 0; försök < LoginAttempt.MaxFörsök - 1; försök++)
            await Fel(client, epost);

        var lyckad = await client.PostAsJsonAsync("/api/auth/login",
            new { email = epost, password = "Demo!1234" });
        lyckad.EnsureSuccessStatusCode();

        // Efter nollställningen ska det krävas fulla fem missar igen. Hade
        // räkningen stått kvar hade nästa miss låst kontot direkt.
        for (var försök = 1; försök < LoginAttempt.MaxFörsök; försök++)
            (await Fel(client, epost)).StatusCode.Should().Be(HttpStatusCode.Unauthorized,
                $"miss {försök} efter en lyckad inloggning");
    }

    /// <summary>
    /// Ett låst konto ska inte heller avslöja sig genom att svara annorlunda
    /// på en adress som inte finns. Båda får samma statuskod.
    /// </summary>
    [Fact]
    public async Task Svaret_avslojar_inte_om_kontot_finns()
    {
        var client = factory.CreateClient();

        var finns = await Fel(client, "sofia@hamnverkstaden.example");
        var finnsInte = await Fel(client, "ingen.alls@hamnverkstaden.example");

        finns.StatusCode.Should().Be(finnsInte.StatusCode);
        (await finns.Content.ReadAsStringAsync()).Should().Be(await finnsInte.Content.ReadAsStringAsync());
    }

    private static Task<HttpResponseMessage> Fel(HttpClient client, string epost)
        => client.PostAsJsonAsync("/api/auth/login", new { email = epost, password = "fel-losenord" });
}
