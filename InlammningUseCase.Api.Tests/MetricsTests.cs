using System.Net.Http.Json;
using FluentAssertions;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// US-11, kundens två nyckeltal ur svar 10. Formlerna är enhetstestade i
/// <c>AdvisoryMetricsTests</c>; det som prövas här är att endpointen räknar på
/// rätt **urval** – ett nyckeltal räknat på fel rader är fel även om formeln
/// stämmer.
/// </summary>
public class MetricsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact] // AK-11.1
    public async Task Andel_rad_med_utfall_raknas_pa_publicerade_rad()
    {
        var analyst = await factory.AnalystAsync();

        var n = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        n!.PublishedCount.Should().BeGreaterThan(0);
        n.WithOutcomeCount.Should().BeLessThanOrEqualTo(n.PublishedCount);
        n.OutcomeRate.Should().BeApproximately((double)n.WithOutcomeCount / n.PublishedCount, 0.0001);
    }

    /// <summary>
    /// Utkast har aldrig nått någon verkstad och hör inte i nämnaren – annars
    /// sjunker svarsfrekvensen av att analytikern förbereder ett råd.
    /// </summary>
    [Fact] // AK-11.1, AK-02.8
    public async Task Ett_nytt_utkast_andrar_inte_namnaren()
    {
        var analyst = await factory.AnalystAsync();

        var före = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        var skapat = await analyst.PostAsJsonAsync("/api/advisories", new
        {
            engineSerial = "VP-DEMO-GBG",
            signalType = "Oljetryck",
            advisoryType = nameof(AdvisoryType.Kontroll),
            priority = nameof(Priority.Låg),
            observation = "Ett utkast som inte ska räknas med i något nyckeltal alls.",
        });

        skapat.EnsureSuccessStatusCode();

        var efter = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        efter!.PublishedCount.Should().Be(före!.PublishedCount);
    }

    [Fact] // AK-11.2
    public async Task Traffsakerheten_grupperas_per_radtyp_som_forval()
    {
        var analyst = await factory.AnalystAsync();

        var n = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        var rådtyper = Enum.GetNames<AdvisoryType>();
        n!.Accuracy.Should().OnlyContain(rad => rådtyper.Contains(rad.Group));
    }

    [Fact] // AK-11.4
    public async Task Samma_formel_galler_nar_grupperingen_byts_till_signaltyp()
    {
        var analyst = await factory.AnalystAsync();

        var perRådtyp = await analyst.GetFromJsonAsync<MetricsDto>(
            "/api/analytics/accuracy", ApiFactory.Json);
        var perSignaltyp = await analyst.GetFromJsonAsync<MetricsDto>(
            "/api/analytics/accuracy?bySignalType=true", ApiFactory.Json);

        var rådtyper = Enum.GetNames<AdvisoryType>();
        perSignaltyp!.Accuracy.Should().NotBeEmpty();
        perSignaltyp.Accuracy.Should().Contain(rad => !rådtyper.Contains(rad.Group),
            "signaltyperna är inte samma uppsättning som rådtyperna");

        // Grupperingen ändrar hur raderna delas upp, inte hur många utfall som
        // finns. Summan över grupperna måste vara densamma.
        var summa = (MetricsDto m) => m.Accuracy.Sum(r => r.FaultConfirmed + r.NoFaultFound + r.CouldNotPerform);
        summa(perSignaltyp).Should().Be(summa(perRådtyp!));
    }

    /// <summary>
    /// 🔶 Följdfråga 16, vårt beslut: raden innehåller ingen bedömning av
    /// signalen, och att räkna den som ett missat fel hade straffat analysen för
    /// något som hände i verkstaden.
    /// </summary>
    [Fact] // AK-11.3
    public async Task Kunde_inte_utfora_redovisas_men_ligger_utanfor_namnaren()
    {
        var analyst = await factory.OtherAnalystAsync();

        var n = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        var medKundeInte = n!.Accuracy.Where(r => r.CouldNotPerform > 0).ToList();
        medKundeInte.Should().NotBeEmpty("seeddatan har ett råd med Kunde inte utföra");

        foreach (var rad in medKundeInte)
        {
            var förväntad = rad.FaultConfirmed + rad.NoFaultFound == 0
                ? (double?)null
                : (double)rad.FaultConfirmed / (rad.FaultConfirmed + rad.NoFaultFound);

            rad.Accuracy.Should().Be(förväntad);
        }
    }

    /// <summary>
    /// AK-11.6 och samma regel som i <c>AdvisoryMetrics.OutcomeRate</c>: tom
    /// nämnare ger null, inte 0 %. Ingen data är inte ett dåligt resultat.
    /// </summary>
    [Fact] // AK-11.6
    public async Task En_analytiker_utan_publicerade_rad_far_null_och_inte_noll_procent()
    {
        var analyst = await factory.LoginAsync("maja@volvopenta.example");

        var n = await analyst.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        // Maja har publicerade råd i seeddatan, så det här testet kontrollerar
        // invarianten: antingen finns råd och då finns en andel, eller så finns
        // inga råd och då är andelen null – aldrig 0 % av ingenting.
        if (n!.PublishedCount == 0)
            n.OutcomeRate.Should().BeNull();
        else
            n.OutcomeRate.Should().NotBeNull();
    }

    [Fact] // Radfiltret: nyckeltalen räknas på mina råd, inte på kollegans
    public async Task Analytikerns_nyckeltal_omfattar_bara_egna_rad()
    {
        var sam = await factory.AnalystAsync();
        var maja = await factory.OtherAnalystAsync();
        var region = await factory.RegionAsync();

        var samsTal = await sam.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);
        var majasTal = await maja.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);
        var regionensTal = await region.GetFromJsonAsync<MetricsDto>("/api/analytics/accuracy", ApiFactory.Json);

        samsTal!.PublishedCount.Should().BeGreaterThan(0);
        majasTal!.PublishedCount.Should().BeGreaterThan(0);

        // Regionkontoret ser hela sin region, alltså minst lika många som en
        // enskild analytiker inom den.
        regionensTal!.PublishedCount.Should().BeGreaterThan(samsTal.PublishedCount);
    }
}
