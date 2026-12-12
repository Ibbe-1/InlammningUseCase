using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Hela flödet UC-1 → UC-4 och returflödet UC-5 → UC-1 A5 genom API-ytan.
/// </summary>
public class AdvisoryFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact] // UC-1 → UC-4
    public async Task Radet_gar_fran_utkast_till_atgardat_genom_hela_flodet()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        // UC-1: analytikern skapar och publicerar
        var created = await CreateDraftAsync(analyst);
        created.Status.Should().Be(nameof(AdvisoryStatus.Utkast));
        created.DueDate.Should().BeNull("förfallodatumet sätts vid publicering");

        var published = await PostAsync(analyst, $"/api/advisories/{created.Id}/publish");
        published.Status.Should().Be(nameof(AdvisoryStatus.Nytt));
        published.DealerId.Should().Be(SeedKeys.DealerGoteborg, "rådet routas till motorns verkstad");

        // AK-02.3: Hög = 72 h från publiceringen, och datumet går inte att skicka in
        published.DueDate!.Value.Should().BeCloseTo(published.PublishedAt!.Value.AddHours(72), TimeSpan.FromMinutes(2));

        // UC-2: verkstadschefen kvitterar
        var acknowledged = await PostAsync(manager, $"/api/advisories/{created.Id}/acknowledge");
        acknowledged.Status.Should().Be(nameof(AdvisoryStatus.Mottaget));

        // UC-2: rådet ligger i inkorgen, hög prioritet först
        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);
        inbox!.Should().Contain(a => a.Id == created.Id);
        inbox.First().Priority.Should().Be(nameof(Priority.Hög));

        // UC-3: chefen fördelar till en namngiven tekniker
        var technicians = await manager.GetFromJsonAsync<List<TechnicianDto>>("/api/technicians", ApiFactory.Json);
        technicians!.Should().OnlyContain(t => t.Id != SeedKeys.TechnicianSofia, "bara egna tekniker");
        var tina = technicians.Single(t => t.Id == SeedKeys.TechnicianTina);

        var scheduled = await PostAsync(manager, $"/api/advisories/{created.Id}/assign",
            new { technicianId = tina.Id, scheduledDate = DateTimeOffset.UtcNow.AddDays(2) });
        scheduled.Status.Should().Be(nameof(AdvisoryStatus.Inbokat));
        scheduled.AssignedTechnicianId.Should().Be(SeedKeys.TechnicianTina);

        // UC-4: teknikern ser uppdraget och registrerar utfallet
        var jobs = await technician.GetFromJsonAsync<List<AdvisoryDto>>("/api/technicians/me/jobs", ApiFactory.Json);
        jobs!.Should().Contain(a => a.Id == created.Id);

        var done = await PostAsync(technician, $"/api/advisories/{created.Id}/outcome",
            new { result = nameof(OutcomeResult.FelBekräftat), workPerformed = "Bytte kylvätskepump.", hours = 3.5 });

        done.Status.Should().Be(nameof(AdvisoryStatus.Åtgärdat));
        done.Outcome!.Result.Should().Be(nameof(OutcomeResult.FelBekräftat));

        // UC-7: händelseloggen har en rad per handling
        var events = await analyst.GetFromJsonAsync<List<EventDto>>($"/api/advisories/{created.Id}/events", ApiFactory.Json);
        events!.Select(e => e.EventType).Should().ContainInOrder(
            nameof(AdvisoryEventType.Skapat),
            nameof(AdvisoryEventType.Publicerat),
            nameof(AdvisoryEventType.Kvitterat),
            nameof(AdvisoryEventType.Tilldelat),
            nameof(AdvisoryEventType.UtfallRegistrerat));
    }

    [Fact] // UC-5 → UC-1 A5, US-16
    public async Task Atersant_rad_routas_om_och_behaller_sin_historik()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();

        var advisory = await CreateDraftAsync(analyst);
        await PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");

        var returned = await PostAsync(manager, $"/api/advisories/{advisory.Id}/return",
            new { comment = "Motorn servas av verkstaden i Stockholm sedan i våras." });

        returned.Status.Should().Be(nameof(AdvisoryStatus.Återsänt));
        returned.ReturnComment.Should().Contain("Stockholm");
        returned.ReturnCount.Should().Be(1);

        // Rådet försvinner ur verkstadens inkorg (AK-06.4)
        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);
        inbox!.Should().NotContain(a => a.Id == advisory.Id);

        // ... och ligger kvar hos analytikern, som routar om det (AK-16.1, AK-16.2)
        var mine = await analyst.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/mine", ApiFactory.Json);
        mine!.Should().Contain(a => a.Id == advisory.Id && a.Status == nameof(AdvisoryStatus.Återsänt));

        var rerouted = await PostAsync(analyst, $"/api/advisories/{advisory.Id}/reroute",
            new { dealerId = SeedKeys.DealerStockholm });

        rerouted.Id.Should().Be(advisory.Id, "samma råd, inte ett nytt");
        rerouted.Status.Should().Be(nameof(AdvisoryStatus.Nytt));
        rerouted.DealerId.Should().Be(SeedKeys.DealerStockholm);

        // AK-16.3 och AK-16.4: hela loggen står kvar, med båda mottagarna
        var events = (await analyst.GetFromJsonAsync<List<EventDto>>($"/api/advisories/{advisory.Id}/events", ApiFactory.Json))!;
        events.Select(e => e.EventType).Should().Contain([
            nameof(AdvisoryEventType.Skapat),
            nameof(AdvisoryEventType.Publicerat),
            nameof(AdvisoryEventType.Återsänt),
            nameof(AdvisoryEventType.Omroutat)
        ]);
        events.Last().Payload.Should().Contain(SeedKeys.DealerGoteborg.ToString());
        events.Last().Payload.Should().Contain(SeedKeys.DealerStockholm.ToString());

        // Rådet syns nu i Stockholms inkorg
        var stockholm = await factory.ManagerStockholmAsync();
        var stockholmInbox = await stockholm.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);
        stockholmInbox!.Should().Contain(a => a.Id == advisory.Id);
    }

    [Fact] // AK-01.2
    public async Task Okant_serienummer_sparar_inte_radet()
    {
        var analyst = await factory.AnalystAsync();

        var response = await analyst.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial = "VP-FINNS-INTE",
            signalType = "Oljetryck",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority = nameof(Priority.Hög),
            observation = "Oljetrycket faller vid varmkörning, kontrollera pump och givare."
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().Contain("Serienumret finns inte");
    }

    [Fact] // AK-02.5
    public async Task Beskrivning_under_20_tecken_publiceras_inte()
    {
        var analyst = await factory.AnalystAsync();

        var response = await analyst.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial = "VP-DEMO-GBG",
            signalType = "Oljetryck",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority = nameof(Priority.Hög),
            observation = "Kolla kylvätskan"
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().Contain("Beskriv vad datan visar");
    }

    [Fact] // AK-01.1
    public async Task Uppslag_pa_motor_fyller_formulärets_lasta_falt()
    {
        var analyst = await factory.AnalystAsync();

        var response = await analyst.GetAsync("/api/engines/VP-DEMO-GBG");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("D6-440").And.Contain("Marint").And.Contain("Nordmarin");
    }

    [Fact] // NFR-5: utan token finns ingen väg in
    public async Task Anrop_utan_token_nekas()
    {
        var anonymous = factory.CreateClient();

        var response = await anonymous.GetAsync("/api/advisories/inbox");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    internal static async Task<AdvisoryDto> CreateDraftAsync(HttpClient analyst, string engineSerial = "VP-DEMO-GBG", string priority = nameof(Priority.Hög))
    {
        var response = await analyst.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial,
            signalType = "Kylvätsketemperatur",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority,
            observation = "Kylvätsketemperaturen ligger 8 grader över normalt vid samma last och varvtal."
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<AdvisoryDto>(ApiFactory.Json))!;
    }

    internal static async Task<AdvisoryDto> PostAsync(HttpClient client, string url, object? body = null)
    {
        var response = body is null
            ? await client.PostAsync(url, null)
            : await client.PostAsJsonAsync(url, body);

        response.StatusCode.Should().Be(HttpStatusCode.OK, $"{url} skulle gå igenom: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<AdvisoryDto>(ApiFactory.Json))!;
    }
}

/// <summary>Nycklar ur seeddatan, så att testerna kan peka på kända rader.</summary>
internal static class SeedKeys
{
    public static readonly Guid DealerGoteborg = Infrastructure.Persistence.SeedData.DealerGoteborg;
    public static readonly Guid DealerStockholm = Infrastructure.Persistence.SeedData.DealerStockholm;
    public static readonly Guid DealerHamburg = Infrastructure.Persistence.SeedData.DealerHamburg;
    public static readonly Guid TechnicianTina = Infrastructure.Persistence.SeedData.TechnicianTina;
    public static readonly Guid TechnicianTomas = Infrastructure.Persistence.SeedData.TechnicianTomas;
    public static readonly Guid TechnicianSofia = Infrastructure.Persistence.SeedData.TechnicianSofia;
}
