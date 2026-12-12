using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// US-08 genom API-ytan. Att de tre uppgifterna är obligatoriska är testat i
/// domänen, men den regeln skyddar ingenting om endpointen råkar acceptera ett
/// halvt utfall ändå – och det är endpointen klienten pratar med.
/// </summary>
public class OutcomeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory] // AK-08.4, svar 6
    [InlineData("", 3.5)]
    [InlineData("   ", 3.5)]
    [InlineData("Bytte kylvätskepump.", 0)]
    [InlineData("Bytte kylvätskepump.", -1)]
    public async Task Ett_halvt_utfall_avvisas_och_radet_star_kvar_pa_inbokat(string arbete, double timmar)
    {
        var (technician, advisoryId) = await InbokatUppdragAsync();

        var svar = await technician.PostAsJsonAsync($"/api/advisories/{advisoryId}/outcome",
            new { result = nameof(OutcomeResult.FelBekräftat), workPerformed = arbete, hours = timmar });

        svar.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var efteråt = await technician.GetFromJsonAsync<AdvisoryDto>($"/api/advisories/{advisoryId}", ApiFactory.Json);
        efteråt!.Status.Should().Be(nameof(AdvisoryStatus.Inbokat), "ett avvisat utfall får inte flytta statusen");
        efteråt.Outcome.Should().BeNull();
    }

    [Fact] // AK-08.1: utfallet är en sluten uppräkning, inte en fritextsträng
    public async Task Ett_utfallsvarde_utanfor_kundens_tre_avvisas()
    {
        var (technician, advisoryId) = await InbokatUppdragAsync();

        var svar = await technician.PostAsJsonAsync($"/api/advisories/{advisoryId}/outcome",
            new { result = "Delvis", workPerformed = "Kontrollerade slangar.", hours = 1.0 });

        svar.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact] // AK-08.5, AK-08.8
    public async Task Ett_komplett_utfall_stanger_radet_och_hamnar_i_handelseloggen()
    {
        var (technician, advisoryId) = await InbokatUppdragAsync();

        var klart = await technician.PostAsJsonAsync($"/api/advisories/{advisoryId}/outcome",
            new
            {
                result = nameof(OutcomeResult.IngetFelHittat),
                workPerformed = "Kontrollerade infästning och givare, inget avvikande.",
                hours = 1.5,
            });

        klart.EnsureSuccessStatusCode();

        var råd = await klart.Content.ReadFromJsonAsync<AdvisoryDto>(ApiFactory.Json);
        råd!.Status.Should().Be(nameof(AdvisoryStatus.Åtgärdat));
        råd.Outcome!.Result.Should().Be(nameof(OutcomeResult.IngetFelHittat));
        råd.Outcome.Hours.Should().Be(1.5);

        var händelser = await technician.GetFromJsonAsync<List<EventDto>>(
            $"/api/advisories/{advisoryId}/events", ApiFactory.Json);

        händelser!.Should().Contain(h => h.EventType == nameof(AdvisoryEventType.UtfallRegistrerat));
    }

    /// <summary>
    /// Ett råd hela vägen till <c>Inbokat</c> hos Tina, så att varje test utgår
    /// från samma läge och inte från vad ett tidigare test råkade lämna efter sig.
    /// </summary>
    private async Task<(HttpClient Technician, Guid AdvisoryId)> InbokatUppdragAsync()
    {
        var analyst = await factory.AnalystAsync();
        var manager = await factory.ManagerGoteborgAsync();
        var technician = await factory.TechnicianTinaAsync();

        var skapat = await analyst.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial = "VP-DEMO-GBG",
            signalType = "Oljetryck",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority = nameof(Priority.Medel),
            observation = "Oljetrycket sjunker långsamt vid varmkörning, kontrollera pump och givare.",
        });

        skapat.EnsureSuccessStatusCode();
        var råd = await skapat.Content.ReadFromJsonAsync<AdvisoryDto>(ApiFactory.Json);

        (await analyst.PostAsync($"/api/advisories/{råd!.Id}/publish", null)).EnsureSuccessStatusCode();
        (await manager.PostAsync($"/api/advisories/{råd.Id}/acknowledge", null)).EnsureSuccessStatusCode();

        var tilldelat = await manager.PostAsJsonAsync($"/api/advisories/{råd.Id}/assign",
            new { technicianId = SeedKeys.TechnicianTina, scheduledDate = DateTimeOffset.UtcNow.AddDays(1) });

        tilldelat.EnsureSuccessStatusCode();

        return (technician, råd.Id);
    }
}
