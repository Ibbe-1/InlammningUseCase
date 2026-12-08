using InlammningUseCase.Domain.Advisories;

namespace InlammningUseCase.Application.Analytics;

/// <summary>En rad i träffsäkerhetsvyn, grupperad per rådtyp eller signaltyp.</summary>
public sealed record AccuracyRow(
    string Group,
    int FaultConfirmed,
    int NoFaultFound,
    int CouldNotPerform,
    double? Accuracy);

/// <summary>
/// Kundens två nyckeltal (svar 10, US-11). Andel råd med utfall står först i
/// alla vyer – en träffsäkerhet räknad på en tredjedel av råden mäter
/// ingenting, och det är precis nuläget.
/// </summary>
public static class AdvisoryMetrics
{
    /// <summary>
    /// Andel publicerade råd som fått ett utfall. Baslinje ca 33 %.
    /// Tom nämnare ger <c>null</c>, inte 0 % – ingen data är inte samma sak
    /// som ett dåligt resultat.
    /// </summary>
    public static double? OutcomeRate(int publishedCount, int withOutcomeCount)
        => publishedCount == 0 ? null : (double)withOutcomeCount / publishedCount;

    /// <summary>
    /// Träffsäkerhet = Fel bekräftat / (Fel bekräftat + Inget fel hittat).
    /// <see cref="OutcomeResult.KundeInteUtföra"/> ligger utanför nämnaren:
    /// raden innehåller ingen bedömning av signalen (🔶 följdfråga 16).
    /// </summary>
    public static double? Accuracy(int faultConfirmed, int noFaultFound)
    {
        var denominator = faultConfirmed + noFaultFound;
        return denominator == 0 ? null : (double)faultConfirmed / denominator;
    }

    /// <summary>
    /// Grupperar utfallen. Förval är rådtyp, kundens egen term ur svar 4;
    /// signaltyp finns kvar som alternativ eftersom det är den gruppering som
    /// kan avgöra om en signal ska dras tillbaka (🔶 följdfråga 17).
    /// </summary>
    public static IReadOnlyList<AccuracyRow> AccuracyByGroup(
        IEnumerable<Advisory> advisories,
        bool bySignalType = false)
    {
        return advisories
            .Where(a => a.Outcome is not null)
            .GroupBy(a => bySignalType ? a.SignalType : a.AdvisoryType.ToString())
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g =>
            {
                var faultConfirmed = g.Count(a => a.Outcome!.Result == OutcomeResult.FelBekräftat);
                var noFaultFound = g.Count(a => a.Outcome!.Result == OutcomeResult.IngetFelHittat);
                var couldNotPerform = g.Count(a => a.Outcome!.Result == OutcomeResult.KundeInteUtföra);

                return new AccuracyRow(g.Key, faultConfirmed, noFaultFound, couldNotPerform,
                    Accuracy(faultConfirmed, noFaultFound));
            })
            .ToList();
    }
}
