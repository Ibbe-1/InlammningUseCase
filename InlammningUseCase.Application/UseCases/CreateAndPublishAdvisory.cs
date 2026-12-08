using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.Common;
using InlammningUseCase.Application.Security;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Application.UseCases;

public sealed record CreateAdvisoryCommand(
    string EngineSerial,
    string SignalType,
    AdvisoryType AdvisoryType,
    Priority Priority,
    string Observation,
    string? RecommendedAction = null,
    Guid? OverrideDealerId = null,
    string? OverrideReason = null);

/// <summary>UC-1, US-01 och US-02. Rådet sparas som utkast.</summary>
public sealed class CreateAdvisory(
    IEngineRepository engines,
    IAdvisoryRepository advisories,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(CreateAdvisoryCommand command, CancellationToken ct = default)
    {
        // AK-01.2: ett okänt serienummer sparar inte rådet.
        var engine = await engines.GetAsync(command.EngineSerial, ct)
                     ?? throw new DomainException("Serienumret finns inte bland registrerade motorer");

        var advisory = Advisory.Create(
            engine,
            user.Id,
            command.SignalType,
            command.AdvisoryType,
            command.Priority,
            command.Observation,
            command.RecommendedAction,
            clock.Now,
            command.OverrideDealerId,
            command.OverrideReason);

        await advisories.AddAsync(advisory, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}

/// <summary>
/// UC-1, publiceringssteget. Förfallodatumet beräknas här och routningen till
/// motorns verkstad sker inom samma begäran (AK-04.1).
/// </summary>
public sealed class PublishAdvisory(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(Guid advisoryId, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        var dealer = await dealers.GetAsync(advisory.DealerId, ct);
        AdvisoryAccess.EnsureCanRead(advisory, user, dealer, securityLog);

        advisory.Publish(user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}
