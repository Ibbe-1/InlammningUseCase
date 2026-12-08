using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.Common;
using InlammningUseCase.Application.Security;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Application.UseCases;

public sealed record RegisterOutcomeCommand(OutcomeResult Result, string WorkPerformed, TimeSpan TimeSpent);

/// <summary>
/// UC-4, US-08. Utfallet är enda vägen till <c>Åtgärdat</c> och sparas som en
/// enda transaktion – inget halvt utfall får finnas.
/// </summary>
public sealed class RegisterOutcome(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(Guid advisoryId, RegisterOutcomeCommand command, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);

        if (user.TechnicianId is null)
            throw new DomainForbiddenException("Bara en tekniker kan registrera ett utfall");

        var outcome = new Outcome(command.Result, command.WorkPerformed, command.TimeSpent,
            user.TechnicianId.Value, clock.Now);

        advisory.RegisterOutcome(outcome, user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}

/// <summary>
/// US-16, UC-1 A5. Samma råd byter mottagare och behåller sitt ID och hela
/// sin händelselogg (AK-16.3).
/// </summary>
public sealed class RerouteAdvisory(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(Guid advisoryId, Guid newDealerId, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);

        _ = await dealers.GetAsync(newDealerId, ct)
            ?? throw new DomainException("Den nya återförsäljaren finns inte");

        advisory.Reroute(newDealerId, user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}
