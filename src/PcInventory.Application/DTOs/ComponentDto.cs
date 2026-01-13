namespace PcInventory.Application.DTOs;

public sealed class RamDto
{
    public Guid Id { get; set; }
    public int Capacity { get; set; }
    public string Unit { get; set; } = "GB";
    public string Description { get; set; } = string.Empty;
}

public sealed class StorageDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "HDD";
    public int CapacityValue { get; set; }
    public string CapacityUnit { get; set; } = "GB";
    public string Description { get; set; } = string.Empty;
}

public sealed class MainBoardDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Usb2Count { get; set; }
    public int Usb3Count { get; set; }
    public int UsbCCount { get; set; }
    public int MaxRamGb { get; set; }
}

public sealed class GpuDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int MemoryGb { get; set; }
    public string Family { get; set; } = string.Empty;
}

public sealed class ProcessorDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Family { get; set; } = string.Empty;
    public string Speed { get; set; } = string.Empty;
}

public sealed class PsuDto
{
    public Guid Id { get; set; }
    public int Wattage { get; set; }
}
