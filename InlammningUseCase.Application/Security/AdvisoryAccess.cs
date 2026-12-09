using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Common;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Application.Security;

/// <summary>
/// Radfiltret ur [06](../../docs/06-teknisk-plan.md#radfilter--vilka-rader-varje-roll-ser).
/// Rollen avgör vilka slags operationer som är tillåtna, radfiltret vilka
/// rader de får träffa. Filtret tillämpas på varje begäran, även när ID:t är
/// känt (AK-13.2, AK-13.3, AK-13.6, MB-2).
/// </summary>
public static class AdvisoryAccess
{
    /// <summary>
    /// Ett råd är öppet så länge det ligger hos verkstaden och inget utfall
    /// är registrerat. <c>Åtgärdat</c> kräver ett komplett utfall och
    /// <c>Återsänt</c> ligger hos analytikern, inte hos verkstaden.
    /// </summary>
    private static bool IsOpenAtDealer(Advisory advisory)
        => advisory.Status is AdvisoryStatus.Nytt or AdvisoryStatus.Mottaget or AdvisoryStatus.Inbokat;

    public static bool CanRead(Advisory advisory, ICurrentUser user, Dealer? dealer) => user.Role switch
    {
        UserRole.Analytiker => advisory.CreatedByAnalyst == user.Id,
        UserRole.Verkstadschef => user.DealerId.HasValue && advisory.DealerId == user.DealerId.Value,
        // Egna tilldelade råd, plus den egna verkstadens öppna råd. Kundens
        // gräns går per återförsäljare (svar 8), och teknikern ska kunna se
        // vad som väntar på verkstaden. Ett Åtgärdat råd som en kollega
        // utförde ligger utanför filtret, och att få läsa ett öppet råd är
        // inte detsamma som att få rapportera utfall på det (AK-13.7, MB-5).
        UserRole.Tekniker => user.DealerId.HasValue
                             && advisory.DealerId == user.DealerId.Value
                             && (IsOpenAtDealer(advisory)
                                 || (user.TechnicianId.HasValue
                                     && advisory.AssignedTechnicianId == user.TechnicianId.Value)),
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
