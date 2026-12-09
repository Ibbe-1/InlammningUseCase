using InlammningUseCase.Application.UseCases;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;
using InlammningUseCase.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace InlammningUseCase.Infrastructure.Persistence;

/// <summary>
/// Seeddata. Motorer och återförsäljare är våra egna tabeller, inte ett
/// externt register (svar 2 och 3), och kunden har godkänt påhittad data.
/// Kunduppgifter och verkstadsnamn är därför hittepå.
///
/// Rådens tillstånd byggs genom den riktiga statusmaskinen, inte genom att
/// sätta Status direkt – så får seeddatan också en korrekt händelselogg.
/// </summary>
public static class SeedData
{
    public const string DemoPassword = "Demo!1234";

    public static readonly Guid DealerGoteborg = new("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DealerStockholm = new("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DealerHamburg = new("33333333-3333-3333-3333-333333333333");

    public static readonly Guid TechnicianTina = new("aaaaaaa1-0000-0000-0000-000000000001");
    public static readonly Guid TechnicianTomas = new("aaaaaaa1-0000-0000-0000-000000000002");
    public static readonly Guid TechnicianSofia = new("aaaaaaa2-0000-0000-0000-000000000001");
    public static readonly Guid TechnicianRavi = new("aaaaaaa2-0000-0000-0000-000000000002");
    public static readonly Guid TechnicianLena = new("aaaaaaa3-0000-0000-0000-000000000001");

    public static readonly Guid UserAnalystSam = new("bbbbbbb0-0000-0000-0000-000000000001");
    public static readonly Guid UserAnalystMaja = new("bbbbbbb0-0000-0000-0000-000000000002");
    public static readonly Guid UserManagerGoteborg = new("bbbbbbb1-0000-0000-0000-000000000001");
    public static readonly Guid UserManagerStockholm = new("bbbbbbb2-0000-0000-0000-000000000001");
    public static readonly Guid UserManagerHamburg = new("bbbbbbb2-0000-0000-0000-000000000002");
    public static readonly Guid UserTechnicianTina = new("bbbbbbb3-0000-0000-0000-000000000001");
    public static readonly Guid UserTechnicianTomas = new("bbbbbbb3-0000-0000-0000-000000000003");
    public static readonly Guid UserTechnicianSofia = new("bbbbbbb3-0000-0000-0000-000000000002");
    public static readonly Guid UserRegion = new("bbbbbbb4-0000-0000-0000-000000000001");
    public static readonly Guid UserAdmin = new("bbbbbbb5-0000-0000-0000-000000000001");

    /// <summary>Antal motorer. Kunden anger några tusen uppkopplade motorer (svar 3).</summary>
    public const int EngineCount = 1200;

    public static async Task EnsureSeededAsync(AppDbContext db, IPasswordHasher hasher, DateTimeOffset now, CancellationToken ct = default)
    {
        if (await db.Dealers.AnyAsync(ct))
            return;

        var dealers = new[]
        {
            new Dealer(DealerGoteborg, "Nordmarin Service Göteborg", "Norden", "SE", "verkstad.goteborg@nordmarin.example"),
            new Dealer(DealerStockholm, "Hamnverkstaden Stockholm", "Norden", "SE", "service@hamnverkstaden.example"),
            new Dealer(DealerHamburg, "Nordsee Motorenservice Hamburg", "Centraleuropa", "DE", "service@nordsee-motoren.example")
        };
        db.Dealers.AddRange(dealers);

        var technicians = new[]
        {
            new Technician(TechnicianTina, DealerGoteborg, "Tina Ek", ["D-serien", "Marint"]),
            new Technician(TechnicianTomas, DealerGoteborg, "Tomas Nilsson", ["Industri"]),
            new Technician(TechnicianSofia, DealerStockholm, "Sofia Lind", ["D-serien"]),
            new Technician(TechnicianRavi, DealerStockholm, "Ravi Patel", ["Marint"], active: false),
            new Technician(TechnicianLena, DealerHamburg, "Lena Vogt", ["Industri", "Marint"])
        };
        db.Technicians.AddRange(technicians);

        db.Users.AddRange(
            new AppUser(UserAnalystSam, "sam@volvopenta.example", "Sam Analytiker", hasher.Hash(DemoPassword), UserRole.Analytiker),
            new AppUser(UserAnalystMaja, "maja@volvopenta.example", "Maja Analytiker", hasher.Hash(DemoPassword), UserRole.Analytiker),
            new AppUser(UserManagerGoteborg, "chef.goteborg@nordmarin.example", "Per Verkstadschef", hasher.Hash(DemoPassword), UserRole.Verkstadschef, DealerGoteborg),
            new AppUser(UserManagerStockholm, "chef.stockholm@hamnverkstaden.example", "Anna Verkstadschef", hasher.Hash(DemoPassword), UserRole.Verkstadschef, DealerStockholm),
            new AppUser(UserManagerHamburg, "chef.hamburg@nordsee-motoren.example", "Jonas Verkstadschef", hasher.Hash(DemoPassword), UserRole.Verkstadschef, DealerHamburg),
            new AppUser(UserTechnicianTina, "tina@nordmarin.example", "Tina Ek", hasher.Hash(DemoPassword), UserRole.Tekniker, DealerGoteborg, TechnicianTina),
            new AppUser(UserTechnicianTomas, "tomas@nordmarin.example", "Tomas Nilsson", hasher.Hash(DemoPassword), UserRole.Tekniker, DealerGoteborg, TechnicianTomas),
            new AppUser(UserTechnicianSofia, "sofia@hamnverkstaden.example", "Sofia Lind", hasher.Hash(DemoPassword), UserRole.Tekniker, DealerStockholm, TechnicianSofia),
            new AppUser(UserRegion, "region.norden@volvopenta.example", "Regionkontor Norden", hasher.Hash(DemoPassword), UserRole.Regionkontor, region: "Norden"),
            new AppUser(UserAdmin, "admin@volvopenta.example", "Systemadmin", hasher.Hash(DemoPassword), UserRole.Admin));

        var engines = BuildEngines();
        db.Engines.AddRange(engines);

        await db.SaveChangesAsync(ct);

        foreach (var advisory in BuildAdvisories(engines, technicians, now))
            await db.Advisories.AddAsync(advisory, ct);

        await db.SaveChangesAsync(ct);
    }

    private static List<Engine> BuildEngines()
    {
        var random = new Random(20261208);
        var dealerIds = new[] { DealerGoteborg, DealerStockholm, DealerHamburg };
        var models = new[] { "D4-300", "D6-440", "D11-510", "D13-900", "TAD1643VE", "TAD734GE" };
        var engines = new List<Engine>(EngineCount);

        for (var i = 1; i <= EngineCount; i++)
        {
            var model = models[random.Next(models.Length)];
            var segment = model.StartsWith("TAD", StringComparison.Ordinal) ? Segment.Industri : Segment.Marint;

            engines.Add(new Engine(
                serialNumber: $"VP-{2024 + (i % 3)}-{i:D5}",
                model: model,
                segment: segment,
                customerId: $"KUND-{random.Next(1, 220):D3}",
                dealerId: dealerIds[random.Next(dealerIds.Length)],
                operatingHours: random.Next(80, 14_000)));
        }

        // Fasta motorer för demo och test, en per verkstad, så att scenariona nedan är läsbara.
        engines.Add(new Engine("VP-DEMO-GBG", "D6-440", Segment.Marint, "KUND-001", DealerGoteborg, 4_210));
        engines.Add(new Engine("VP-DEMO-STO", "D13-900", Segment.Marint, "KUND-002", DealerStockholm, 9_870));
        engines.Add(new Engine("VP-DEMO-HAM", "TAD1643VE", Segment.Industri, "KUND-003", DealerHamburg, 2_040));

        return engines;
    }

    private static IEnumerable<Advisory> BuildAdvisories(List<Engine> engines, Technician[] technicians, DateTimeOffset now)
    {
        var gbg = engines.First(e => e.SerialNumber == "VP-DEMO-GBG");
        var sto = engines.First(e => e.SerialNumber == "VP-DEMO-STO");
        var ham = engines.First(e => e.SerialNumber == "VP-DEMO-HAM");
        var tina = technicians.First(t => t.Id == TechnicianTina);
        var sofia = technicians.First(t => t.Id == TechnicianSofia);

        // 1. Utkast – syns inte i någon inkorg (AK-02.8)
        yield return New(gbg, UserAnalystSam, "Oljetryck", AdvisoryType.Kontroll, Priority.Låg,
            "Svagt sjunkande oljetryck över de senaste 300 drifttimmarna, ännu inom gränsvärdet.", now.AddHours(-2));

        // 2. Nytt, hög prioritet
        var advisory2 = New(gbg, UserAnalystSam, "Kylvätsketemperatur", AdvisoryType.Kontroll, Priority.Hög,
            "Kylvätsketemperaturen ligger 8 grader över normalt vid samma last och varvtal sedan tre veckor.", now.AddHours(-20));
        advisory2.Publish(UserAnalystSam, now.AddHours(-19));
        yield return advisory2;

        // 3. Nytt och försenat – publicerat för länge sedan (AK-05.3)
        var advisory3 = New(sto, UserAnalystMaja, "Bränsletryck", AdvisoryType.Byte, Priority.Hög,
            "Bränsletrycket varierar kraftigt vid låg last, mönstret stämmer med en sliten matarpump.", now.AddHours(-200));
        advisory3.Publish(UserAnalystMaja, now.AddHours(-199));
        yield return advisory3;

        // 4. Mottaget
        var advisory4 = New(gbg, UserAnalystSam, "Vibration", AdvisoryType.Justering, Priority.Medel,
            "Ökad vibration i mätserien vid 1800 varv, troligen obalans efter senaste propellerbytet.", now.AddHours(-72));
        advisory4.Publish(UserAnalystSam, now.AddHours(-71));
        advisory4.Acknowledge(UserManagerGoteborg, now.AddHours(-70));
        yield return advisory4;

        // 5. Inbokat hos tekniker Tina
        var advisory5 = New(gbg, UserAnalystSam, "Laddluftstryck", AdvisoryType.Kontroll, Priority.Medel,
            "Laddluftstrycket faller långsamt under full last, kontrollera slangar och intercooler.", now.AddHours(-96));
        advisory5.Publish(UserAnalystSam, now.AddHours(-95));
        advisory5.Acknowledge(UserManagerGoteborg, now.AddHours(-94));
        advisory5.Assign(tina, now.AddDays(3), UserManagerGoteborg, now.AddHours(-93));
        yield return advisory5;

        // 6. Åtgärdat, fel bekräftat
        var advisory6 = New(gbg, UserAnalystSam, "Kylvätsketemperatur", AdvisoryType.Byte, Priority.Hög,
            "Temperaturavvikelse tillsammans med fallande flöde, mönstret pekar på en trasig kylvätskepump.", now.AddDays(-20));
        advisory6.Publish(UserAnalystSam, now.AddDays(-20));
        advisory6.Acknowledge(UserManagerGoteborg, now.AddDays(-19));
        advisory6.Assign(tina, now.AddDays(-15), UserManagerGoteborg, now.AddDays(-19));
        advisory6.RegisterOutcome(
            new Outcome(OutcomeResult.FelBekräftat, "Bytte kylvätskepump och tryckprovade systemet.", TimeSpan.FromHours(3.5), TechnicianTina, now.AddDays(-15)),
            UserTechnicianTina, now.AddDays(-15));
        yield return advisory6;

        // 7. Åtgärdat, inget fel hittat – så att träffsäkerheten inte är 100 %
        var advisory7 = New(sto, UserAnalystMaja, "Vibration", AdvisoryType.Kontroll, Priority.Låg,
            "Periodisk vibration i mätserien, kan vara givarfel men bör kontrolleras vid nästa service.", now.AddDays(-25));
        advisory7.Publish(UserAnalystMaja, now.AddDays(-25));
        advisory7.Acknowledge(UserManagerStockholm, now.AddDays(-24));
        advisory7.Assign(sofia, now.AddDays(-18), UserManagerStockholm, now.AddDays(-24));
        advisory7.RegisterOutcome(
            new Outcome(OutcomeResult.IngetFelHittat, "Kontrollerade infästning och givare, inget avvikande.", TimeSpan.FromHours(1.5), TechnicianSofia, now.AddDays(-18)),
            UserTechnicianSofia, now.AddDays(-18));
        yield return advisory7;

        // 8. Åtgärdat, kunde inte utföra – ligger utanför träffsäkerhetens nämnare
        var advisory8 = New(sto, UserAnalystMaja, "Bränsletryck", AdvisoryType.Justering, Priority.Medel,
            "Bränsletrycket ligger under nominellt vid hög last, justering av regulatorn rekommenderas.", now.AddDays(-12));
        advisory8.Publish(UserAnalystMaja, now.AddDays(-12));
        advisory8.Acknowledge(UserManagerStockholm, now.AddDays(-11));
        advisory8.Assign(sofia, now.AddDays(-6), UserManagerStockholm, now.AddDays(-11));
        advisory8.RegisterOutcome(
            new Outcome(OutcomeResult.KundeInteUtföra, "Båten låg inte i hamn vid besöket, nytt försök bokas.", TimeSpan.FromHours(0.5), TechnicianSofia, now.AddDays(-6)),
            UserTechnicianSofia, now.AddDays(-6));
        yield return advisory8;

        // 9. Återsänt – ligger hos analytikern och väntar på omroutning (US-16)
        var advisory9 = New(ham, UserAnalystSam, "Oljetryck", AdvisoryType.Kontroll, Priority.Hög,
            "Oljetrycket faller vid varmkörning, kontrollera oljepump och tryckgivare på aggregatet.", now.AddDays(-5));
        advisory9.Publish(UserAnalystSam, now.AddDays(-5));
        advisory9.Return("Motorn står hos kunden i Rostock och servas av verkstaden där, inte av oss.", UserManagerHamburg, now.AddDays(-4));
        yield return advisory9;
    }

    private static Advisory New(Engine engine, Guid analystId, string signalType, AdvisoryType type, Priority priority, string observation, DateTimeOffset createdAt)
        => Advisory.Create(engine, analystId, signalType, type, priority, observation, null, createdAt);
}
