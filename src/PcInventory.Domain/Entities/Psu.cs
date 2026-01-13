using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class Psu : BaseEntity, ICatalogEntity
{
    public int Wattage { get; private set; }

    private Psu() { }

    public Psu(int wattage)
    {
        Update(wattage);
    }

    public void Update(int wattage)
    {
        if (wattage <= 0) throw new ArgumentOutOfRangeException(nameof(wattage));
        Wattage = wattage;
    }
}
