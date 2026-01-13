using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class Gpu : BaseEntity, ICatalogEntity
{
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int MemoryGb { get; private set; }
    public string Family { get; private set; } = string.Empty;

    private Gpu() { }

    public Gpu(string brand, string model, int memoryGb, string family)
    {
        Update(brand, model, memoryGb, family);
    }

    public void Update(string brand, string model, int memoryGb, string family)
    {
        if (string.IsNullOrWhiteSpace(brand)) throw new ArgumentException("Brand is required", nameof(brand));
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model is required", nameof(model));
        if (memoryGb <= 0) throw new ArgumentOutOfRangeException(nameof(memoryGb));

        Brand = brand;
        Model = model;
        MemoryGb = memoryGb;
        Family = family;
    }
}
