using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.Analytics;
using InlammningUseCase.Application.Common;
using InlammningUseCase.Application.Security;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;
using InlammningUseCase.Domain.Technicians;

namespace InlammningUseCase.Application.UseCases;

/// <summary>
/// Läsvägarna. Varje lista är filtrerad innan den lämnar lagret, så att ID:n
/// inte går att samla in genom att lista först och läsa sen (MB-2).
/// </summary>
public sealed class AdvisoryQueries(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    ITechnicianRepository technicians,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    private static readonly AdvisoryStatus[] OpenStatuses =
        [AdvisoryStatus.Nytt, AdvisoryStatus.Mottaget, AdvisoryStatus.Inbokat];

    public async Task<Advisory> GetAsync(Guid advisoryId, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);
        return advisory;
    }

    public async Task<IReadOnlyList<AdvisoryEvent>> EventsAsync(Guid advisoryId, CancellationToken ct = default)
        => (await GetAsync(advisoryId, ct)).Events;

    /// <summary>
    /// UC-2, US-05. Hög först, därefter närmast förfallodatum (AK-05.2).
    /// Utkast och återsända råd ligger inte i inkorgen (AK-02.8, AK-06.4).
    /// </summary>
    public async Task<IReadOnlyList<Advisory>> DealerInboxAsync(CancellationToken ct = default)
    {
        var dealerId = user.DealerId
                       ?? throw new DomainForbiddenException("Kontot är inte kopplat till någon återförsäljare");

        var rows = await advisories.ForDealerAsync(dealerId, ct);

        return rows
            .Where(a => OpenStatuses.Contains(a.Status))
            .OrderByDescending(a => a.Priority)
            .ThenBy(a => a.DueDate ?? DateTimeOffset.MaxValue)
            .ToList();
    }

    /// <summary>UC-4, AK-15.5. Teknikern ser bara sina egna tilldelade uppdrag.</summary>
    public async Task<IReadOnlyList<Advisory>> TechnicianJobsAsync(CancellationToken ct = default)
    {
        var technicianId = user.TechnicianId
                           ?? throw new DomainForbiddenException("Kontot är inte kopplat till någon tekniker");

        var rows = await advisories.ForTechnicianAsync(technicianId, ct);

        return rows
            .Where(a => a.Status == AdvisoryStatus.Inbokat)
            .OrderBy(a => a.ScheduledDate ?? DateTimeOffset.MaxValue)
            .ToList();
    }

    /// <summary>
    /// Analytikerns egna råd (US-16, AK-16.1). Återsända råd ligger kvar hos
    /// sin upphovsman – det är hen som ska routa om dem.
    /// </summary>
    public async Task<IReadOnlyList<Advisory>> MyAdvisoriesAsync(CancellationToken ct = default)
        => (await advisories.ForAnalystAsync(user.Id, ct))
            .OrderByDescending(a => a.CreatedAt)
            .ToList();

    /// <summary>AK-15.4: bara aktiva tekniker hos den egna återförsäljaren.</summary>
    public async Task<IReadOnlyList<Technician>> MyTechniciansAsync(CancellationToken ct = default)
    {
        var dealerId = user.DealerId
                       ?? throw new DomainForbiddenException("Kontot är inte kopplat till någon återförsäljare");

        return await technicians.ActiveForDealerAsync(dealerId, ct);
    }

    public int OverdueCount(IEnumerable<Advisory> rows) => rows.Count(a => a.IsOverdue(clock.Now));
}

/// <summary>Sammanställning av kundens två nyckeltal för ett urval råd.</summary>
public sealed record MetricsSummary(
    int PublishedCount,
    int WithOutcomeCount,
    double? OutcomeRate,
    IReadOnlyList<AccuracyRow> Accuracy);

/// <summary>En rad i regionkontorets uppföljning (US-12).</summary>
public sealed record DealerResponseRow(
    Guid DealerId,
    string DealerName,
    string Region,
    int PublishedCount,
    int WithOutcomeCount,
    double? OutcomeRate,
    int OverdueCount,
    int ReturnCount);

/// <summary>
/// UC-6. Nyckeltalen räknas på publicerade råd: ett utkast har aldrig nått
/// någon verkstad och hör inte i nämnaren.
/// </summary>
public sealed class AnalyticsQueries(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    ICurrentUser user,
    IClock clock)
{
    public async Task<MetricsSummary> AccuracyAsync(bool bySignalType = false, CancellationToken ct = default)
    {
        var rows = await ScopedPublishedAsync(ct);

        return new MetricsSummary(
            rows.Count,
            rows.Count(a => a.Outcome is not null),
            AdvisoryMetrics.OutcomeRate(rows.Count, rows.Count(a => a.Outcome is not null)),
            AdvisoryMetrics.AccuracyByGroup(rows, bySignalType));
    }

    /// <summary>
    /// MB-6: nätverksjämförelsen är regionkontorets vy. Rollkravet ligger på
    /// endpointen, och urvalet här följer regionkontorets eget radfilter.
    /// </summary>
    public async Task<IReadOnlyList<DealerResponseRow>> DealerResponseAsync(CancellationToken ct = default)
    {
        var rows = await ScopedPublishedAsync(ct);
        var allDealers = await dealers.AllAsync(ct);
        var now = clock.Now;

        return rows
            .GroupBy(a => a.DealerId)
            .Select(g =>
            {
                var dealer = allDealers.FirstOrDefault(d => d.Id == g.Key);
                var withOutcome = g.Count(a => a.Outcome is not null);

                return new DealerResponseRow(
                    g.Key,
                    dealer?.Name ?? "(okänd)",
                    dealer?.Region ?? "(okänd)",
                    g.Count(),
                    withOutcome,
                    AdvisoryMetrics.OutcomeRate(g.Count(), withOutcome),
                    g.Count(a => a.IsOverdue(now)),
                    g.Sum(a => a.ReturnCount));
            })
            .OrderBy(r => r.DealerName, StringComparer.CurrentCulture)
            .ToList();
    }

    private async Task<List<Advisory>> ScopedPublishedAsync(CancellationToken ct)
    {
        var published = await advisories.PublishedAsync(ct);

        if (user.Role == Domain.Users.UserRole.Analytiker)
            return published.Where(a => a.CreatedByAnalyst == user.Id).ToList();

        if (user.Role == Domain.Users.UserRole.Regionkontor && user.Region is not null)
        {
            var inRegion = (await dealers.AllAsync(ct))
                .Where(d => d.Region == user.Region)
                .Select(d => d.Id)
                .ToHashSet();

            return published.Where(a => inRegion.Contains(a.DealerId)).ToList();
        }

        return published.ToList();
    }
}
