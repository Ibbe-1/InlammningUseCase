namespace InlammningUseCase.Domain.Advisories;

/// <summary>
/// Förfallodatumet är en ren funktion av prioritet och publiceringstid
/// (svar 5, AK-02.3). Det är inget inmatningsfält – AK-02.4 säger uttryckligen
/// att det inte går att skriva över.
/// </summary>
public static class DueDatePolicy
{
    public static int HoursFor(Priority priority) => priority switch
    {
        Priority.Hög => 72,
        Priority.Medel => 336,
        Priority.Låg => 720,
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Okänd prioritet")
    };

    public static DateTimeOffset DueDateFor(Priority priority, DateTimeOffset publishedAt)
        => publishedAt.AddHours(HoursFor(priority));
}
