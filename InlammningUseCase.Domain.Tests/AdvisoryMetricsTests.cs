using FluentAssertions;
using InlammningUseCase.Application.Analytics;
using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Domain.Tests;

/// <summary>
/// Kundens två nyckeltal (svar 10, US-11). Det som är lätt att få fel:
/// `Kunde inte utföra` ska ligga utanför träffsäkerhetens nämnare, och en tom
/// nämnare ska inte bli 0 %.
/// </summary>
public class AdvisoryMetricsTests
{
    [Fact]
    public void Andel_rad_med_utfall_raknas_pa_publicerade_rad()
        => AdvisoryMetrics.OutcomeRate(publishedCount: 9, withOutcomeCount: 3).Should().BeApproximately(0.3333, 0.0001);

    [Fact]
    public void Tom_namnare_ger_inget_varde_inte_noll_procent()
    {
        AdvisoryMetrics.OutcomeRate(0, 0).Should().BeNull();
        AdvisoryMetrics.Accuracy(0, 0).Should().BeNull();
    }

    [Fact]
    public void Traffsakerhet_ar_fel_bekraftat_delat_med_bedomda_rad()
        => AdvisoryMetrics.Accuracy(faultConfirmed: 3, noFaultFound: 1).Should().Be(0.75);

    [Fact]
    public void Kunde_inte_utfora_ligger_utanfor_namnaren()
    {
        var advisories = new[]
        {
            WithOutcome(OutcomeResult.FelBekräftat, AdvisoryType.Kontroll),
            WithOutcome(OutcomeResult.IngetFelHittat, AdvisoryType.Kontroll),
            WithOutcome(OutcomeResult.KundeInteUtföra, AdvisoryType.Kontroll)
        };

        var row = AdvisoryMetrics.AccuracyByGroup(advisories).Single();

        row.FaultConfirmed.Should().Be(1);
        row.NoFaultFound.Should().Be(1);
        row.CouldNotPerform.Should().Be(1);
        row.Accuracy.Should().Be(0.5, "nämnaren är 1 + 1, inte 1 + 1 + 1");
    }

    [Fact]
    public void Grupperingen_ar_per_radtyp_som_forval()
    {
        var advisories = new[]
        {
            WithOutcome(OutcomeResult.FelBekräftat, AdvisoryType.Byte),
            WithOutcome(OutcomeResult.FelBekräftat, AdvisoryType.Kontroll),
            WithOutcome(OutcomeResult.IngetFelHittat, AdvisoryType.Kontroll)
        };

        var rows = AdvisoryMetrics.AccuracyByGroup(advisories);

        rows.Should().HaveCount(2);
        rows.Single(r => r.Group == nameof(AdvisoryType.Byte)).Accuracy.Should().Be(1.0);
        rows.Single(r => r.Group == nameof(AdvisoryType.Kontroll)).Accuracy.Should().Be(0.5);
    }

    [Fact]
    public void Grupperingen_kan_bytas_till_signaltyp()
    {
        var advisories = new[]
        {
            WithOutcome(OutcomeResult.FelBekräftat, AdvisoryType.Kontroll),
            WithOutcome(OutcomeResult.IngetFelHittat, AdvisoryType.Byte)
        };

        var rows = AdvisoryMetrics.AccuracyByGroup(advisories, bySignalType: true);

        rows.Should().HaveCount(1, "båda råden har samma signaltyp");
        rows.Single().Group.Should().Be("Kylvätsketemperatur");
    }

    [Fact]
    public void Rad_utan_utfall_rankas_inte_i_traffsakerheten()
        => AdvisoryMetrics.AccuracyByGroup([Given.Published()]).Should().BeEmpty();

    private static Advisory WithOutcome(OutcomeResult result, AdvisoryType type)
    {
        var advisory = Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur", type,
            Priority.Hög, Given.ValidObservation, null, Given.Now);
        advisory.Publish(Given.Analyst, Given.Now);
        advisory.Acknowledge(Given.Manager, Given.Now);

        var technician = Given.Technician();
        advisory.Assign(technician, Given.Now.AddDays(1), Given.Manager, Given.Now);
        advisory.RegisterOutcome(
            new Outcome(result, "Kontrollerade enligt rådet.", TimeSpan.FromHours(2), technician.Id, Given.Now),
            technician.Id, Given.Now);

        return advisory;
    }
}
