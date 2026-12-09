using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;

namespace InlammningUseCase.Domain.Tests;

/// <summary>Testdata. Håller "Givet"-delen av acceptanskriterierna på ett ställe.</summary>
internal static class Given
{
    public static readonly Guid DealerA = new("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DealerB = new("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Analyst = new("bbbbbbb0-0000-0000-0000-000000000001");
    public static readonly Guid Manager = new("bbbbbbb1-0000-0000-0000-000000000001");
    public static readonly DateTimeOffset Now = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    public const string ValidObservation =
        "Kylvätsketemperaturen ligger 8 grader över normalt vid samma last och varvtal.";

    public static Engine Engine(Guid? dealerId = null)
        => new("VP-2025-00001", "D6-440", Segment.Marint, "KUND-001", dealerId ?? DealerA, 4210);

    public static Technician Technician(Guid? dealerId = null, bool active = true)
        => new(Guid.NewGuid(), dealerId ?? DealerA, "Tina Ek", ["D-serien"], active);

    /// <summary>Ett nyskapat utkast.</summary>
    public static Advisory Draft(Priority priority = Priority.Hög, Engine? engine = null)
        => Advisory.Create(engine ?? Engine(), Analyst, "Kylvätsketemperatur", AdvisoryType.Kontroll,
            priority, ValidObservation, null, Now);

    /// <summary>Ett publicerat råd, status Nytt.</summary>
    public static Advisory Published(Priority priority = Priority.Hög)
    {
        var advisory = Draft(priority);
        advisory.Publish(Analyst, Now);
        return advisory;
    }

    /// <summary>Ett kvitterat råd, status Mottaget.</summary>
    public static Advisory Acknowledged(Priority priority = Priority.Hög)
    {
        var advisory = Published(priority);
        advisory.Acknowledge(Manager, Now);
        return advisory;
    }

    /// <summary>Ett inbokat råd med tilldelad tekniker.</summary>
    public static (Advisory Advisory, Technician Technician) Scheduled()
    {
        var advisory = Acknowledged();
        var technician = Technician();
        advisory.Assign(technician, Now.AddDays(3), Manager, Now);
        return (advisory, technician);
    }

    /// <summary>Ett åtgärdat råd med ett komplett, registrerat utfall.</summary>
    public static Advisory Answered(OutcomeResult result = OutcomeResult.FelBekräftat)
    {
        var (advisory, technician) = Scheduled();
        advisory.RegisterOutcome(
            new Outcome(result, "Rengjorde värmeväxlarens sjövattensida", TimeSpan.FromHours(2),
                technician.Id, Now),
            technician.Id, Now);
        return advisory;
    }
}
