using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class Processor : BaseEntity, ICatalogEntity
{
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string Family { get; private set; } = string.Empty;
    public string Speed { get; private set; } = string.Empty;

    private Processor() { }

    public Processor(string brand, string model, string family, string speed)
    {
        Update(brand, model, family, speed);
    }

    public void Update(string brand, string model, string family, string speed)
    {
        if (string.IsNullOrWhiteSpace(brand)) throw new ArgumentException("Brand is required", nameof(brand));
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model is required", nameof(model));

        Brand = brand;
        Model = model;
        Family = family;
        Speed = speed;
    }
}
