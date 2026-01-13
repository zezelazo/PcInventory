namespace PcInventory.Domain.Entities;

public class MainBoardSupportedGpu
{
    public Guid MainBoardId { get; set; }
    public MainBoard? MainBoard { get; set; }

    public Guid GpuId { get; set; }
    public Gpu? Gpu { get; set; }
}
