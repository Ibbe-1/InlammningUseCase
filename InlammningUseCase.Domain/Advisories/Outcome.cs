using InlammningUseCase.Domain.Common;

namespace InlammningUseCase.Domain.Advisories;

/// <summary>
/// Utfallet, tre obligatoriska uppgifter enligt svar 6: resultatet, vad som
/// gjordes och hur lång tid det tog (AK-08.4). Artikelnummer utgår i v1.
/// Sparas som en enda transaktion – ett halvt utfall får inte finnas.
/// </summary>
public class Outcome
{
    private Outcome() { }

    public Outcome(OutcomeResult result, string workPerformed, TimeSpan timeSpent, Guid registeredBy, DateTimeOffset registeredAt)
    {
        if (!Enum.IsDefined(result))
            throw new DomainException("Välj ett utfall: Fel bekräftat, Inget fel hittat eller Kunde inte utföra");

        if (string.IsNullOrWhiteSpace(workPerformed))
            throw new DomainException("Beskriv vad som gjordes");

        if (timeSpent <= TimeSpan.Zero)
            throw new DomainException("Ange hur lång tid det tog");

        Id = Guid.NewGuid();
        Result = result;
        WorkPerformed = workPerformed.Trim();
        TimeSpent = timeSpent;
        RegisteredBy = registeredBy;
        RegisteredAt = registeredAt;
    }

    public Guid Id { get; private set; }
    public Guid AdvisoryId { get; private set; }
    public OutcomeResult Result { get; private set; }
    public string WorkPerformed { get; private set; } = null!;
    public TimeSpan TimeSpent { get; private set; }
    public Guid RegisteredBy { get; private set; }
    public DateTimeOffset RegisteredAt { get; private set; }

    internal void AttachTo(Guid advisoryId) => AdvisoryId = advisoryId;
}
