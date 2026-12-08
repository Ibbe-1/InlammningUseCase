namespace InlammningUseCase.Domain.Dealers;

/// <summary>Återförsäljare med verkstad. Seedad tabell.</summary>
public class Dealer
{
    private Dealer() { }

    public Dealer(Guid id, string name, string region, string country, string contactEmail)
    {
        Id = id;
        Name = name;
        Region = region;
        Country = country;
        ContactEmail = contactEmail;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Region { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string ContactEmail { get; private set; } = null!;
}
