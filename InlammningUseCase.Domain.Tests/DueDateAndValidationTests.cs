using FluentAssertions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Domain.Tests;

/// <summary>
/// Förfallodatumet och de obligatoriska fälten. Tiderna är kundens (svar 5) –
/// våra egna gissningar var tre gånger för korta.
/// </summary>
public class DueDatePolicyTests
{
    [Theory] // AK-02.3
    [InlineData(Priority.Hög, 72)]
    [InlineData(Priority.Medel, 336)]
    [InlineData(Priority.Låg, 720)]
    public void Forfallodatum_foljer_prioriteten(Priority priority, int expectedHours)
    {
        DueDatePolicy.HoursFor(priority).Should().Be(expectedHours);

        var advisory = Given.Draft(priority);
        advisory.Publish(Given.Analyst, Given.Now);

        advisory.DueDate.Should().Be(Given.Now.AddHours(expectedHours));
    }

    [Fact] // AK-02.4
    public void Forfallodatumet_ar_inget_inmatningsfalt()
    {
        // Det finns ingen publik väg att sätta DueDate – inget fält i formuläret,
        // inget fält i API-kontraktet, ingen setter här.
        var setter = typeof(Advisory).GetProperty(nameof(Advisory.DueDate))!.SetMethod!;

        setter.IsPublic.Should().BeFalse();
    }

    [Fact]
    public void Utkast_har_inget_forfallodatum_forran_det_publiceras()
        => Given.Draft().DueDate.Should().BeNull();

    [Fact] // AK-05.3
    public void Forsenat_rad_markeras_mot_det_harledda_forfallodatumet()
    {
        var advisory = Given.Published(Priority.Hög);

        advisory.IsOverdue(Given.Now.AddHours(71)).Should().BeFalse();
        advisory.IsOverdue(Given.Now.AddHours(73)).Should().BeTrue();
    }

    [Fact] // AK-05.3: försenat = förfallodatumet har passerat UTAN utfall
    public void Kvittens_och_inbokning_gor_inte_ett_rad_icke_forsenat()
    {
        var (advisory, _) = Given.Scheduled();

        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
        advisory.IsOverdue(Given.Now.AddHours(73)).Should().BeTrue("bara ett utfall svarar på frågan");
    }

    [Fact] // AK-05.3
    public void Ett_rad_med_registrerat_utfall_ar_aldrig_forsenat()
    {
        var advisory = Given.Answered();

        advisory.IsOverdue(Given.Now.AddHours(73)).Should().BeFalse();
        advisory.IsOverdue(Given.Now.AddYears(1)).Should().BeFalse();
    }

    [Fact] // AK-05.3: ett negativt utfall är också ett svar
    public void Aven_inget_fel_hittat_tar_rad_ur_forsenat()
        => Given.Answered(OutcomeResult.IngetFelHittat)
            .IsOverdue(Given.Now.AddYears(1)).Should().BeFalse();

    [Fact] // AK-05.3
    public void Utkast_kan_inte_vara_forsenat()
        => Given.Draft().IsOverdue(Given.Now.AddYears(1)).Should().BeFalse();
}

public class CreateAdvisoryValidationTests
{
    [Theory] // AK-02.5
    [InlineData("Kolla kylvätskan")]
    [InlineData("   ")]
    [InlineData("")]
    public void Beskrivning_under_20_tecken_kastar(string observation)
    {
        var act = () => Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur",
            AdvisoryType.Kontroll, Priority.Hög, observation, null, Given.Now);

        act.Should().Throw<DomainException>().WithMessage(Advisory.ObservationTooShort);
    }

    [Fact] // AK-02.6
    public void Radtyp_maste_vara_vald()
    {
        var act = () => Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur",
            default, Priority.Hög, Given.ValidObservation, null, Given.Now);

        act.Should().Throw<DomainException>().WithMessage("Välj rådtyp*");
    }

    [Fact] // AK-02.6
    public void Prioritet_maste_vara_vald()
    {
        var act = () => Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur",
            AdvisoryType.Kontroll, default, Given.ValidObservation, null, Given.Now);

        act.Should().Throw<DomainException>().WithMessage("Välj prioritet*");
    }

    [Fact] // AK-02.7
    public void Rekommenderad_atgard_ar_valfri()
    {
        var advisory = Given.Draft();
        advisory.Publish(Given.Analyst, Given.Now);

        advisory.RecommendedAction.Should().BeNull();
        advisory.Status.Should().Be(AdvisoryStatus.Nytt);
    }

    [Fact] // AK-04.1
    public void Radet_routas_till_motorns_verkstad()
        => Given.Draft().DealerId.Should().Be(Given.DealerA);

    [Fact] // AK-04.3
    public void Annan_mottagare_an_motorns_kraver_orsak()
    {
        var act = () => Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur",
            AdvisoryType.Kontroll, Priority.Hög, Given.ValidObservation, null, Given.Now,
            overrideDealerId: Given.DealerB);

        act.Should().Throw<DomainException>().WithMessage("Ange orsak*");
    }

    [Fact] // AK-04.3
    public void Annan_mottagare_loggar_bade_foreslagen_och_vald()
    {
        var advisory = Advisory.Create(Given.Engine(), Given.Analyst, "Kylvätsketemperatur",
            AdvisoryType.Kontroll, Priority.Hög, Given.ValidObservation, null, Given.Now,
            overrideDealerId: Given.DealerB, overrideReason: "Kunden ligger i Stockholm den här säsongen");

        advisory.DealerId.Should().Be(Given.DealerB);

        var e = advisory.Events.Last(x => x.EventType == AdvisoryEventType.MottagareÅsidosatt);
        e.Payload.Should().Contain(Given.DealerA.ToString());
        e.Payload.Should().Contain(Given.DealerB.ToString());
        e.Payload.Should().Contain("Stockholm");
    }

    [Fact] // AK-14.1
    public void Varje_handling_lamnar_en_handelse_med_typ_aktor_och_tidpunkt()
    {
        var advisory = Given.Published();

        advisory.Events.Should().HaveCount(2);
        advisory.Events.Should().AllSatisfy(e =>
        {
            e.ActorId.Should().NotBe(Guid.Empty);
            e.Timestamp.Should().Be(Given.Now);
            e.Payload.Should().NotBeEmpty();
        });
    }

    [Fact] // AK-14.2
    public void Handelseloggen_gar_inte_att_andra_utifran()
    {
        var advisory = Given.Published();

        // Events är en kopia: den som får listan kan inte lägga till i aggregatet.
        advisory.Events.Should().BeAssignableTo<IReadOnlyList<AdvisoryEvent>>();
        (advisory.Events is ICollection<AdvisoryEvent> { IsReadOnly: false }).Should().BeFalse();
    }
}
