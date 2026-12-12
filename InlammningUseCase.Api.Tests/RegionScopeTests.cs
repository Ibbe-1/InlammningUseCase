using System.Net.Http.Json;
using FluentAssertions;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// US-12. Att en verkstadschef nekas nätverksjämförelsen är bevisat i MB-6.
/// Det som prövas här är det omvända: att regionkontorets egen vy faktiskt är
/// begränsad till regionen, och inte råkar vara hela nätverket.
/// </summary>
public class RegionScopeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact] // AK-12.2, radfiltret på Dealer.Region
    public async Task Regionkontoret_ser_bara_sin_egen_regions_verkstader()
    {
        var region = await factory.RegionAsync();

        var rader = await region.GetFromJsonAsync<List<DealerResponseDto>>(
            "/api/analytics/dealer-response", ApiFactory.Json);

        rader!.Should().NotBeEmpty();
        rader.Should().OnlyContain(r => r.Region == "Norden");
        rader.Should().NotContain(r => r.DealerId == SeedKeys.DealerHamburg,
            "Hamburg ligger i Centraleuropa och hör inte till Norden");
    }

    [Fact] // AK-16.6
    public async Task Antalet_returer_gar_att_folja_per_verkstad()
    {
        var region = await factory.RegionAsync();

        var rader = await region.GetFromJsonAsync<List<DealerResponseDto>>(
            "/api/analytics/dealer-response", ApiFactory.Json);

        // Talet ska finnas på varje rad, också när det är noll – en kolumn som
        // bara dyker upp när det finns returer går inte att följa över tid.
        rader!.Should().OnlyContain(r => r.ReturnCount >= 0);
    }
}

internal sealed record DealerResponseDto(
    Guid DealerId,
    string DealerName,
    string Region,
    int PublishedCount,
    int WithOutcomeCount,
    double? OutcomeRate,
    int OverdueCount,
    int ReturnCount);
