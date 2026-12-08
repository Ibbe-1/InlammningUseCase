using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Application.Security;

/// <summary>
/// Radfiltret ur [06](../../docs/06-behorighet-och-dataatkomst.md). Rollen
/// avgör vilka slags operationer som är tillåtna, radfiltret vilka rader de
/// får träffa. Filtret tillämpas på varje begäran, även när ID:t är känt
/// (AK-13.2, AK-13.3, MB-2).
/// </summary>
public static class AdvisoryAccess
{
    public static bool CanRead(Advisory advisory, ICurrentUser user, Dealer? dealer) => user.Role switch
    {
        UserRole.Analytiker => advisory.CreatedByAnalyst == user.Id,
        UserRole.Verkstadschef => user.DealerId.HasValue && advisory.DealerId == user.DealerId.Value,
        UserRole.Tekniker => user.DealerId.HasValue
                             && advisory.DealerId == user.DealerId.Value
                             && user.TechnicianId.HasValue
                             && advisory.AssignedTechnicianId == user.TechnicianId.Value,
        UserRole.Regionkontor => user.Region is null || (dealer is not null && dealer.Region == user.Region),
        // Admin läser inte råd – förvaltning kräver inte innehållet.
        _ => false
    };

    /// <summary>
    /// Kastar <see cref="DomainForbiddenException"/> – 403 med tom svarskropp,
    /// inte 404. Avvägningen står i 06, "403 eller 404?".
    /// </summary>
    public static void EnsureCanRead(Advisory advisory, ICurrentUser user, Dealer? dealer, ISecurityLog securityLog)
    {
        if (CanRead(advisory, user, dealer))
            return;

        securityLog.Denied(user.Id, user.Role, $"advisory/{advisory.Id}", "utanför radfiltret");
        throw new DomainForbiddenException("Du har inte åtkomst till det här rådet");
    }
}
