using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class Storage : BaseEntity, ICatalogEntity
{
    public string Type { get; private set; } = "HDD"; // SSD or HDD
    public int CapacityValue { get; private set; }
    public string CapacityUnit { get; private set; } = "GB";
    public string Description { get; private set; } = string.Empty;

    private Storage() { }

    public Storage(string type, int capacityValue, string capacityUnit)
    {
        Update(type, capacityValue, capacityUnit);
    }

    public void Update(string type, int capacityValue, string capacityUnit)
    {
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type is required", nameof(type));
        if (capacityValue <= 0) throw new ArgumentOutOfRangeException(nameof(capacityValue));
        if (string.IsNullOrWhiteSpace(capacityUnit)) throw new ArgumentException("CapacityUnit is required", nameof(capacityUnit));

        Type = type.ToUpperInvariant();
        CapacityValue = capacityValue;
        CapacityUnit = capacityUnit.ToUpperInvariant();
        RecalculateDescription();
    }

    public void RecalculateDescription()
        => Description = $"{CapacityValue} {CapacityUnit} {Type}";
}
