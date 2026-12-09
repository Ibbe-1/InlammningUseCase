using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Ett test per missbruksberättelse, enligt tabellen i
/// [04](../docs/04-user-stories.md#missbruksberättelser--tester).
/// Varje test visar att <b>nekandet</b> fungerar – inte att den tillåtna vägen
/// gör det.
/// </summary>
public class MisuseStoryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact] // MB-1: POST /api/advisories som Verkstadschef → 403
    public async Task MB1_Verkstadschef_kan_inte_skapa_serviceraad()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var response = await manager.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial = "VP-DEMO-GBG",
            signalType = "Oljetryck",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority = nameof(Priority.Hög),
            observation = "Vi tror att den här motorn behöver en kontroll av oljetrycket."
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact] // MB-2: GET /api/advisories/{annans-id} som Verkstadschef → 403, tom svarskropp
    public async Task MB2_Verkstadschef_kan_inte_lasa_annan_verkstads_rad()
    {
        var analyst = await factory.AnalystAsync();
        var goteborg = await factory.ManagerGoteborgAsync();
        var stockholm = await factory.ManagerStockholmAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");

        // Rätt verkstad kommer in …
        (await goteborg.GetAsync($"/api/advisories/{advisory.Id}")).StatusCode
            .Should().Be(HttpStatusCode.OK);

        // … grannen gör det inte, inte ens med ID:t i handen.
        var response = await stockholm.GetAsync($"/api/advisories/{advisory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await response.Content.ReadAsStringAsync()).Should().BeEmpty(
            "inte motormodell, inte kundnamn, inte ens i ett felmeddelande");

        // Listan läcker inte heller ID:t.
        var inbox = await stockholm.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);
        inbox!.Should().NotContain(a => a.Id == advisory.Id);
    }

    [Fact] // MB-3: POST /assign med tekniker från annan DealerId → 403, status oförändrad
    public async Task MB3_Tilldelning_over_verkstadsgrans_nekas_och_statusen_star_kvar()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");

        var response = await manager.PostAsJsonAsync($"/api/advisories/{advisory.Id}/assign", new
        {
            technicianId = SeedKeys.TechnicianSofia, // tekniker hos Stockholm
            scheduledDate = DateTimeOffset.UtcNow.AddDays(2)
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Status.Should().Be(nameof(AdvisoryStatus.Mottaget));
        after.AssignedTechnicianId.Should().BeNull();
    }

    [Fact] // MB-4: försök sätta Åtgärdat utan Outcome
    public async Task MB4_Det_finns_ingen_vag_till_atgardat_utan_utfall()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");

        // Det finns ingen endpoint som sätter status. Varken PATCH …
        var patch = await manager.PatchAsJsonAsync($"/api/advisories/{advisory.Id}/status",
            new { status = nameof(AdvisoryStatus.Åtgärdat) });
        patch.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed);

        // … eller POST.
        var post = await manager.PostAsJsonAsync($"/api/advisories/{advisory.Id}/status",
            new { status = nameof(AdvisoryStatus.Åtgärdat) });
        post.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed);

        // Och ett utfall på ett råd som inte är inbokat nekas av statusmaskinen.
        var outcome = await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.FelBekräftat),
            workPerformed = "Städar inkorgen",
            hours = 0.1
        });
        outcome.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Forbidden);

        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Status.Should().Be(nameof(AdvisoryStatus.Mottaget));
    }

    [Fact] // MB-5: POST /return som Tekniker → 403
    public async Task MB5_Tekniker_kan_inte_atersanda_sitt_uppdrag()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await Scheduled(analyst, manager);

        var response = await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/return",
            new { comment = "Det här vill jag inte göra" });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Status.Should().Be(nameof(AdvisoryStatus.Inbokat));
    }

    [Fact] // MB-5: andra POST /outcome på samma råd → 409
    public async Task MB5_Utfallet_gar_inte_att_skriva_om_med_ett_andra_utfall()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await Scheduled(analyst, manager);

        var first = await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.FelBekräftat),
            workPerformed = "Bytte kylvätskepump.",
            hours = 3.5
        });
        first.StatusCode.Should().Be(HttpStatusCode.OK);

        var second = await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.IngetFelHittat),
            workPerformed = "Ändrar mig, hittade inget.",
            hours = 0.5
        });

        second.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Outcome!.Result.Should().Be(nameof(OutcomeResult.FelBekräftat), "det första utfallet står kvar");
    }

    [Fact] // MB-6: GET /api/analytics/dealer-response som Verkstadschef → 403
    public async Task MB6_Verkstadschef_kan_inte_jamfora_sig_med_natverket()
    {
        var manager = await factory.ManagerGoteborgAsync();
        var region = await factory.RegionAsync();

        (await manager.GetAsync("/api/analytics/dealer-response")).StatusCode
            .Should().Be(HttpStatusCode.Forbidden);

        // Regionkontoret är vyns ägare.
        (await region.GetAsync("/api/analytics/dealer-response")).StatusCode
            .Should().Be(HttpStatusCode.OK);
    }

    [Fact] // MB-7: ingen PUT/DELETE på /outcome eller /events
    public async Task MB7_Utfall_och_handelser_gar_inte_att_andra_eller_radera()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await Scheduled(analyst, manager);
        await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.FelBekräftat),
            workPerformed = "Bytte kylvätskepump.",
            hours = 3.5
        });

        var allowed = new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed };

        foreach (var url in new[] { $"/api/advisories/{advisory.Id}/outcome", $"/api/advisories/{advisory.Id}/events" })
        {
            (await analyst.PutAsJsonAsync(url, new { result = nameof(OutcomeResult.IngetFelHittat) })).StatusCode
                .Should().BeOneOf(allowed, $"PUT {url} ska inte finnas");

            (await analyst.DeleteAsync(url)).StatusCode
                .Should().BeOneOf(allowed, $"DELETE {url} ska inte finnas");
        }

        // Utfallet står kvar oförändrat.
        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Outcome!.Result.Should().Be(nameof(OutcomeResult.FelBekräftat));
    }

    [Fact] // AK-13.3
    public async Task Tekniker_far_lasa_egna_verkstadens_oppna_rad()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");

        var response = await technician.GetAsync($"/api/advisories/{advisory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK,
            "gränsen går per återförsäljare (svar 8) – teknikern ska se vad som väntar på verkstaden");

        // Men arbetslistan är fortfarande bara de egna tilldelade uppdragen.
        var jobs = await technician.GetFromJsonAsync<List<AdvisoryDto>>("/api/technicians/me/jobs", ApiFactory.Json);
        jobs!.Should().NotContain(a => a.Id == advisory.Id, "Mina uppdrag är inte verkstadens inkorg");
    }

    [Fact] // AK-13.6
    public async Task Tekniker_kan_inte_lasa_annan_verkstads_rad()
    {
        var analyst = await factory.AnalystAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst, engineSerial: "VP-DEMO-STO");
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");

        var response = await technician.GetAsync($"/api/advisories/{advisory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact] // AK-13.6
    public async Task Tekniker_kan_inte_lasa_atgardat_rad_som_en_kollega_utforde()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");

        // Kollegan Tomas på samma verkstad får jobbet, och rapporterar det.
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/assign",
            new { technicianId = SeedKeys.TechnicianTomas, scheduledDate = DateTimeOffset.UtcNow.AddDays(2) });

        // Innan utfallet är rådet öppet och därmed läsbart för Tina.
        (await technician.GetAsync($"/api/advisories/{advisory.Id}")).StatusCode
            .Should().Be(HttpStatusCode.OK);

        var tomas = await factory.TechnicianTomasAsync();
        await AdvisoryFlowTests.PostAsync(tomas, $"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.FelBekräftat),
            workPerformed = "Rengjorde sjövattensidan på laddluftkylaren",
            hours = 2.5
        });

        var response = await technician.GetAsync($"/api/advisories/{advisory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden,
            "ett åtgärdat råd är en kollegas arbete och bedömning, inte Tinas uppdrag");
    }

    [Fact] // AK-13.7, MB-5
    public async Task Tekniker_kan_inte_registrera_utfall_pa_nagon_annans_uppdrag()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/assign",
            new { technicianId = SeedKeys.TechnicianTomas, scheduledDate = DateTimeOffset.UtcNow.AddDays(2) });

        var response = await technician.PostAsJsonAsync($"/api/advisories/{advisory.Id}/outcome", new
        {
            result = nameof(OutcomeResult.FelBekräftat),
            workPerformed = "Tog jobbet eftersom jag ändå var där",
            hours = 1.0
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden,
            "att få läsa den egna verkstadens öppna råd är inte att få rapportera på dem");
    }

    [Fact] // AK-16.5
    public async Task Verkstadschef_kan_inte_routa_om_ett_atersant_rad()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/return",
            new { comment = "Fel verkstad, motorn står i Stockholm." });

        var response = await manager.PostAsJsonAsync($"/api/advisories/{advisory.Id}/reroute",
            new { dealerId = SeedKeys.DealerStockholm });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact] // AK-06.3
    public async Task Retur_utan_kommentar_lamnar_statusen_oforandrad()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");

        var response = await manager.PostAsJsonAsync($"/api/advisories/{advisory.Id}/return", new { comment = "   " });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var after = await manager.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisory.Id}", ApiFactory.Json);
        after!.Status.Should().Be(nameof(AdvisoryStatus.Nytt));
    }

    [Fact] // Analytikerns radfilter: kollegans råd är inte mitt
    public async Task Analytiker_ser_bara_sina_egna_rad()
    {
        var sam = await factory.AnalystAsync();
        var maja = await factory.OtherAnalystAsync();

        var advisory = await AdvisoryFlowTests.CreateDraftAsync(sam);

        (await maja.GetAsync($"/api/advisories/{advisory.Id}")).StatusCode
            .Should().Be(HttpStatusCode.Forbidden);
    }

    private static async Task<AdvisoryDto> Scheduled(HttpClient analyst, HttpClient manager)
    {
        var advisory = await AdvisoryFlowTests.CreateDraftAsync(analyst);
        await AdvisoryFlowTests.PostAsync(analyst, $"/api/advisories/{advisory.Id}/publish");
        await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/acknowledge");

        return await AdvisoryFlowTests.PostAsync(manager, $"/api/advisories/{advisory.Id}/assign",
            new { technicianId = SeedKeys.TechnicianTina, scheduledDate = DateTimeOffset.UtcNow.AddDays(2) });
    }
}
