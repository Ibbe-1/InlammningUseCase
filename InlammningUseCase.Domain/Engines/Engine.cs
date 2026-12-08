namespace InlammningUseCase.Domain.Engines;

/// <summary>Marint eller industri (svar 4).</summary>
public enum Segment
{
    Marint = 1,
    Industri = 2
}

/// <summary>
/// Motor. Seedad tabell (svar 2 och 3), inte ett externt register.
/// <see cref="DealerId"/> är obligatorisk: varje motor hör till exakt en
/// återförsäljare, vilket tar bort hela fallet "ingen ansvarig verkstad"
/// (AK-01.4).
/// </summary>
public class Engine
{
    private Engine() { }

    public Engine(string serialNumber, string model, Segment segment, string customerId, Guid dealerId, int operatingHours)
    {
        SerialNumber = serialNumber;
        Model = model;
        Segment = segment;
        CustomerId = customerId;
        DealerId = dealerId;
        OperatingHours = operatingHours;
    }

    public string SerialNumber { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public Segment Segment { get; private set; }
    public string CustomerId { get; private set; } = null!;
    public Guid DealerId { get; private set; }
    public int OperatingHours { get; private set; }
}
