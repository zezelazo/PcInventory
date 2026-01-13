using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class Ram : BaseEntity, ICatalogEntity
{
    public int Capacity { get; private set; }
    public string Unit { get; private set; } = "GB";
    public string Description { get; private set; } = string.Empty;

    private Ram() { }

    public Ram(int capacity, string unit)
    {
        Update(capacity, unit);
    }

    public void Update(int capacity, string unit)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        if (string.IsNullOrWhiteSpace(unit)) throw new ArgumentException("Unit is required", nameof(unit));

        Capacity = capacity;
        Unit = unit.ToUpperInvariant();
        RecalculateDescription();
    }

    public void RecalculateDescription()
        => Description = $"{Capacity} {Unit}";
}
