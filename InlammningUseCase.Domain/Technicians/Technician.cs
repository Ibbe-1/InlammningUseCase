namespace InlammningUseCase.Domain.Technicians;

/// <summary>
/// Tekniker hos en återförsäljare. Verkstaden äger sina egna teknikerrader –
/// listan kommer inte ur någon katalog.
/// </summary>
public class Technician
{
    private Technician() { }

    public Technician(Guid id, Guid dealerId, string name, IEnumerable<string>? certifications = null, bool active = true)
    {
        Id = id;
        DealerId = dealerId;
        Name = name;
        Certifications = certifications?.ToList() ?? new List<string>();
        Active = active;
    }

    public Guid Id { get; private set; }
    public Guid DealerId { get; private set; }
    public string Name { get; private set; } = null!;
    public List<string> Certifications { get; private set; } = new();
    public bool Active { get; private set; }
}
