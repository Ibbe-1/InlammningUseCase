using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.Common;
using InlammningUseCase.Application.Security;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Application.UseCases;

/// <summary>UC-2, AK-06.1. Kvittensen är verkstadens svar på "kom det fram?".</summary>
public sealed class AcknowledgeAdvisory(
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

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);

        advisory.Acknowledge(user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}

/// <summary>
/// UC-3, US-15. Tekniker och datum i samma anrop – statusmaskinen kräver båda
/// för <c>Inbokat</c>.
/// </summary>
public sealed class AssignTechnician(
    IAdvisoryRepository advisories,
    ITechnicianRepository technicians,
    IDealerRepository dealers,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(Guid advisoryId, Guid? technicianId, DateTimeOffset? scheduledDate, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);

        var technician = technicianId.HasValue
            ? await technicians.GetAsync(technicianId.Value, ct)
            : null;

        // MB-3: en tekniker hos en annan verkstad är ett nekande, inte ett valideringsfel.
        if (technicianId.HasValue && technician is null)
            throw new DomainException("Teknikern finns inte");

        if (technician is not null && technician.DealerId != advisory.DealerId)
        {
            securityLog.Denied(user.Id, user.Role, $"advisory/{advisory.Id}/assign",
                "tekniker hos annan återförsäljare");
        }

        // Domänen nekar också, oavsett vad den här handlern kommer ihåg att kontrollera.
        advisory.Assign(technician, scheduledDate, user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}

/// <summary>
/// UC-5, US-06. Rådet går tillbaka till analytikern med en kommentar – det
/// stängs inte (svar 2).
/// </summary>
public sealed class ReturnAdvisory(
    IAdvisoryRepository advisories,
    IDealerRepository dealers,
    IUnitOfWork unitOfWork,
    ICurrentUser user,
    ISecurityLog securityLog,
    IClock clock)
{
    public async Task<Advisory> ExecuteAsync(Guid advisoryId, string? comment, CancellationToken ct = default)
    {
        var advisory = await advisories.GetAsync(advisoryId, ct)
                       ?? throw new NotFoundException("Rådet finns inte");

        AdvisoryAccess.EnsureCanRead(advisory, user, await dealers.GetAsync(advisory.DealerId, ct), securityLog);

        advisory.Return(comment, user.Id, clock.Now);
        await unitOfWork.SaveChangesAsync(ct);
        return advisory;
    }
}
