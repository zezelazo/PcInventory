namespace PcInventory.Application.DTOs;

public sealed class MainBoardDetailDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Usb2Count { get; set; }
    public int Usb3Count { get; set; }
    public int UsbCCount { get; set; }
    public int MaxRamGb { get; set; }
    public List<Guid> SupportedProcessorIds { get; set; } = new();
    public List<Guid> SupportedGpuIds { get; set; } = new();
}
