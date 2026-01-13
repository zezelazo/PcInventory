namespace PcInventory.Domain.Entities;

public class MainBoardSupportedCpu
{
    public Guid MainBoardId { get; set; }
    public MainBoard? MainBoard { get; set; }

    public Guid ProcessorId { get; set; }
    public Processor? Processor { get; set; }
}
