using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// US-05: verkstadens inkorg. Testerna här handlar om vad inkorgen innehåller
/// och i vilken ordning – inte om vad den nekar, det ligger i
/// <see cref="MisuseStoryTests"/>.
/// </summary>
public class InboxTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact] // AK-05.1
    public async Task Inkorgen_innehaller_bara_den_egna_verkstadens_rad()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);

        inbox!.Should().NotBeEmpty();
        inbox.Should().OnlyContain(a => a.DealerId == SeedKeys.DealerGoteborg);
    }

    [Fact] // AK-05.2
    public async Task Inkorgen_sorterar_hog_prioritet_forst_och_sedan_narmast_forfallodatum()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);

        var rang = (string prioritet) => prioritet switch
        {
            nameof(Priority.Hög) => 3,
            nameof(Priority.Medel) => 2,
            _ => 1
        };

        inbox.Should().NotBeNull();
        inbox!.Select(a => rang(a.Priority)).Should().BeInDescendingOrder();

        foreach (var grupp in inbox!.GroupBy(a => a.Priority))
            grupp.Select(a => a.DueDate ?? DateTimeOffset.MaxValue).Should().BeInAscendingOrder();
    }

    [Fact] // AK-02.8
    public async Task Utkast_ligger_inte_i_nagon_inkorg()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);

        inbox!.Should().NotContain(a => a.Status == nameof(AdvisoryStatus.Utkast));
    }

    [Fact] // AK-06.4: ett återsänt råd ligger hos analytikern, inte i inkorgen
    public async Task Atersanda_rad_ligger_inte_kvar_i_inkorgen()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);

        inbox!.Should().NotContain(a => a.Status == nameof(AdvisoryStatus.Återsänt));
        inbox.Should().NotContain(a => a.Status == nameof(AdvisoryStatus.Åtgärdat));
    }

    /// <summary>
    /// Motorns uppgifter är punkt 4 i kundens fältlista och det verkstaden får
    /// se (svar 8). Utan dem kan inkorgen varken visa motortyp eller filtrera
    /// på slutkund, som AK-05.5 kräver.
    /// </summary>
    [Fact] // AK-05.5, svar 4
    public async Task Inkorgens_rader_bar_med_sig_motorns_uppgifter()
    {
        var manager = await factory.ManagerGoteborgAsync();

        var inbox = await manager.GetFromJsonAsync<List<AdvisoryDto>>("/api/advisories/inbox", ApiFactory.Json);

        inbox!.Should().OnlyContain(a => a.Engine != null);
        inbox.Should().OnlyContain(a => a.Engine!.SerialNumber == a.EngineSerial);
        inbox.Should().OnlyContain(a => a.Engine!.CustomerId.Length > 0);
        inbox.Should().OnlyContain(a => a.Engine!.Model.Length > 0);
    }

    [Fact] // AK-15.5: teknikerns lista bär också motorn, av samma skäl
    public async Task Teknikerns_uppdrag_bar_med_sig_motorns_uppgifter()
    {
        var technician = await factory.TechnicianTinaAsync();

        var jobs = await technician.GetFromJsonAsync<List<AdvisoryDto>>("/api/technicians/me/jobs", ApiFactory.Json);

        jobs!.Should().NotBeEmpty();
        jobs.Should().OnlyContain(a => a.Engine != null);
        jobs.Should().OnlyContain(a => a.AssignedTechnicianId == SeedKeys.TechnicianTina);
    }
}
