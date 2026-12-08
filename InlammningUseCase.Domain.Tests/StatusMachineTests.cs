using FluentAssertions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Domain.Tests;

/// <summary>
/// De fyra tvingande reglerna i statusmaskinen, en testklass per regel plus
/// det normala flödet. Reglerna står i
/// [07](../docs/07-losningsforslag-och-arkitektur.md#statusmaskin).
/// </summary>
public class StatusMachineTests
{
    // ── Regel 1: Inbokat kräver både datum och tilldelad tekniker (US-15) ──

    [Fact] // AK-15.1
    public void Inbokat_utan_tilldelad_tekniker_kastar()
    {
        var advisory = Given.Acknowledged();

        var act = () => advisory.Assign(null, Given.Now.AddDays(3), Given.Manager, Given.Now);

        act.Should().Throw<DomainException>()
            .WithMessage("Ett inbokat råd måste ha en tilldelad tekniker");
        advisory.Status.Should().Be(AdvisoryStatus.Mottaget);
    }

    [Fact] // AK-15.2
    public void Inbokat_utan_datum_kastar()
    {
        var advisory = Given.Acknowledged();

        var act = () => advisory.Assign(Given.Technician(), null, Given.Manager, Given.Now);

        act.Should().Throw<DomainException>().WithMessage("Ange datum för besöket");
        advisory.Status.Should().Be(AdvisoryStatus.Mottaget);
    }

    [Fact] // AK-15.3
    public void Inbokat_med_bade_datum_och_aktiv_tekniker_gar_igenom()
    {
        var (advisory, technician) = Given.Scheduled();

        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
        advisory.AssignedTechnicianId.Should().Be(technician.Id);
        advisory.Events.Should().Contain(e => e.EventType == AdvisoryEventType.Tilldelat);
    }

    [Fact] // MB-3
    public void Tilldelning_over_verkstadsgrans_nekas_av_domanen()
    {
        var advisory = Given.Acknowledged();
        var strangerTechnician = Given.Technician(Given.DealerB);

        var act = () => advisory.Assign(strangerTechnician, Given.Now.AddDays(1), Given.Manager, Given.Now);

        act.Should().Throw<DomainForbiddenException>();
        advisory.Status.Should().Be(AdvisoryStatus.Mottaget);
        advisory.AssignedTechnicianId.Should().BeNull();
    }

    [Fact] // AK-15.6
    public void Omtilldelning_loggar_bade_gammal_och_ny_tekniker_och_stannar_i_inbokat()
    {
        var (advisory, firstTechnician) = Given.Scheduled();
        var secondTechnician = Given.Technician();

        advisory.Assign(secondTechnician, Given.Now.AddDays(4), Given.Manager, Given.Now);

        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
        advisory.AssignedTechnicianId.Should().Be(secondTechnician.Id);

        var reassignment = advisory.Events.Last(e => e.EventType == AdvisoryEventType.Omtilldelat);
        reassignment.Payload.Should().Contain(firstTechnician.Id.ToString());
        reassignment.Payload.Should().Contain(secondTechnician.Name);
    }

    // ── Regel 2: Åtgärdat kräver ett komplett utfall (US-08, MB-4) ──

    [Fact] // MB-4
    public void Atgardat_utan_utfall_gar_inte_att_satta()
    {
        var (advisory, _) = Given.Scheduled();

        // Det finns ingen setter på Status och ingen endpoint som sätter den.
        typeof(Advisory).GetProperty(nameof(Advisory.Status))!.SetMethod!.IsPublic.Should().BeFalse();
        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
    }

    [Theory] // AK-08.4: tre obligatoriska uppgifter, inte en
    [InlineData("", 2.0)]
    [InlineData("   ", 2.0)]
    [InlineData("Bytte kylvätskepump", 0)]
    [InlineData("Bytte kylvätskepump", -1)]
    public void Atgardat_utan_komplett_utfall_kastar(string workPerformed, double hours)
    {
        var (advisory, technician) = Given.Scheduled();

        var act = () => advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, workPerformed, TimeSpan.FromHours(hours), technician.Id, Given.Now),
            Given.Manager, Given.Now);

        act.Should().Throw<DomainException>();
        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
        advisory.Outcome.Should().BeNull();
    }

    [Fact]
    public void Utfall_pa_rad_som_inte_ar_inbokat_kastar()
    {
        var advisory = Given.Published();

        var act = () => advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte pump", TimeSpan.FromHours(2), Guid.NewGuid(), Given.Now),
            Given.Manager, Given.Now);

        act.Should().Throw<DomainException>();
        advisory.Status.Should().Be(AdvisoryStatus.Nytt);
    }

    [Fact] // MB-5
    public void Andra_utfallet_pa_samma_rad_kastar_konflikt()
    {
        var (advisory, technician) = Given.Scheduled();
        advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte kylvätskepump", TimeSpan.FromHours(3), technician.Id, Given.Now),
            technician.Id, Given.Now);

        var act = () => advisory.RegisterOutcome(
            new Outcome(OutcomeResult.IngetFelHittat, "Skrev om", TimeSpan.FromHours(1), technician.Id, Given.Now),
            technician.Id, Given.Now);

        act.Should().Throw<DomainConflictException>();
        advisory.Outcome!.Result.Should().Be(OutcomeResult.FelBekräftat);
    }

    [Fact] // MB-5
    public void Annan_tekniker_an_den_tilldelade_far_inte_registrera_utfall()
    {
        var (advisory, _) = Given.Scheduled();

        var act = () => advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte pump", TimeSpan.FromHours(2), Guid.NewGuid(), Given.Now),
            Given.Manager, Given.Now);

        act.Should().Throw<DomainForbiddenException>();
        advisory.Status.Should().Be(AdvisoryStatus.Inbokat);
    }

    [Fact] // AK-08.3
    public void Komplett_utfall_tar_radet_till_atgardat()
    {
        var (advisory, technician) = Given.Scheduled();

        advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte kylvätskepump och tryckprovade.", TimeSpan.FromHours(3.5), technician.Id, Given.Now),
            technician.Id, Given.Now);

        advisory.Status.Should().Be(AdvisoryStatus.Åtgärdat);
        advisory.Outcome.Should().NotBeNull();
        advisory.Events.Should().Contain(e => e.EventType == AdvisoryEventType.UtfallRegistrerat);
    }

    // ── Regel 3: Återsänt kräver en kommentar (US-06, AK-06.3) ──

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Atersant_utan_kommentar_kastar_och_statusen_ar_oforandrad(string? comment)
    {
        var advisory = Given.Acknowledged();

        var act = () => advisory.Return(comment, Given.Manager, Given.Now);

        act.Should().Throw<DomainException>()
            .WithMessage("Ange en kommentar om varför rådet skickas tillbaka");
        advisory.Status.Should().Be(AdvisoryStatus.Mottaget);
        advisory.ReturnComment.Should().BeNull();
    }

    [Fact] // AK-06.4, AK-06.5
    public void Atersant_med_kommentar_tar_bort_tilldelningen_och_loggar_bada()
    {
        var (advisory, technician) = Given.Scheduled();

        advisory.Return("Motorn servas av verkstaden i Rostock, inte av oss.", Given.Manager, Given.Now);

        advisory.Status.Should().Be(AdvisoryStatus.Återsänt);
        advisory.ReturnComment.Should().Be("Motorn servas av verkstaden i Rostock, inte av oss.");
        advisory.AssignedTechnicianId.Should().BeNull();
        advisory.ScheduledDate.Should().BeNull();

        var returned = advisory.Events.Last(e => e.EventType == AdvisoryEventType.Återsänt);
        returned.Payload.Should().Contain("Rostock");
        returned.Payload.Should().Contain(technician.Id.ToString());
    }

    [Fact] // AK-06.6
    public void Atgardat_rad_kan_inte_atersandas()
    {
        var (advisory, technician) = Given.Scheduled();
        advisory.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte pump", TimeSpan.FromHours(2), technician.Id, Given.Now),
            technician.Id, Given.Now);

        var act = () => advisory.Return("Ville inte ha det här", Given.Manager, Given.Now);

        act.Should().Throw<DomainException>();
        advisory.Status.Should().Be(AdvisoryStatus.Åtgärdat);
    }

    // ── Regel 4: Återsänt är inte terminalt, omroutningen bevarar loggen ──

    [Fact] // AK-16.2, AK-16.3, AK-16.4
    public void Atersant_till_nytt_bevarar_id_och_handelselogg()
    {
        var (advisory, _) = Given.Scheduled();
        var originalId = advisory.Id;
        advisory.Return("Fel verkstad, motorn står i Rostock.", Given.Manager, Given.Now);
        var eventsBefore = advisory.Events.Count;

        advisory.Reroute(Given.DealerB, Given.Analyst, Given.Now.AddHours(1));

        advisory.Id.Should().Be(originalId, "det är samma råd, inte ett nytt");
        advisory.Status.Should().Be(AdvisoryStatus.Nytt);
        advisory.DealerId.Should().Be(Given.DealerB);
        advisory.Events.Count.Should().Be(eventsBefore + 1, "omroutningen lägger till en händelse, den tar inte bort några");
        advisory.Events.Should().Contain(e => e.EventType == AdvisoryEventType.Skapat);
        advisory.Events.Should().Contain(e => e.EventType == AdvisoryEventType.Tilldelat);
        advisory.Events.Should().Contain(e => e.EventType == AdvisoryEventType.Återsänt);

        var reroute = advisory.Events.Last();
        reroute.EventType.Should().Be(AdvisoryEventType.Omroutat);
        reroute.Payload.Should().Contain(Given.DealerA.ToString(), "tidigare mottagare ska stå i loggen");
        reroute.Payload.Should().Contain(Given.DealerB.ToString(), "ny mottagare ska stå i loggen");
        reroute.Payload.Should().Contain("Rostock", "returkommentaren ska stå i loggen");
    }

    [Fact] // AK-16.6
    public void Antalet_returer_rankas_per_rad()
    {
        var advisory = Given.Published();
        advisory.Return("Fel verkstad", Given.Manager, Given.Now);
        advisory.Reroute(Given.DealerB, Given.Analyst, Given.Now);
        advisory.Return("Fel verkstad igen", Given.Manager, Given.Now);

        advisory.ReturnCount.Should().Be(2);
    }

    [Fact]
    public void Bara_atersanda_rad_kan_routas_om()
    {
        var advisory = Given.Published();

        var act = () => advisory.Reroute(Given.DealerB, Given.Analyst, Given.Now);

        act.Should().Throw<DomainException>();
        advisory.DealerId.Should().Be(Given.DealerA);
    }

    // ── Statusflödet i övrigt ──

    [Fact] // AK-06.2
    public void Inbokat_gar_inte_direkt_fran_nytt()
    {
        var advisory = Given.Published();

        var act = () => advisory.Assign(Given.Technician(), Given.Now.AddDays(1), Given.Manager, Given.Now);

        act.Should().Throw<DomainException>();
        advisory.Status.Should().Be(AdvisoryStatus.Nytt);
    }

    [Fact] // AK-02.8
    public void Nytt_rad_borjar_som_utkast()
        => Given.Draft().Status.Should().Be(AdvisoryStatus.Utkast);

    [Fact]
    public void Ett_rad_kan_bara_publiceras_en_gang()
    {
        var advisory = Given.Published();

        var act = () => advisory.Publish(Given.Analyst, Given.Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Kvittens_kraver_status_nytt()
    {
        var advisory = Given.Acknowledged();

        var act = () => advisory.Acknowledge(Given.Manager, Given.Now);

        act.Should().Throw<DomainException>();
    }
}
