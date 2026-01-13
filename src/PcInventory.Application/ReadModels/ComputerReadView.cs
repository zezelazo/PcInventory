namespace PcInventory.Application.ReadModels;

/// <summary>
/// Mapeo de la vista materializada vw_computers_read.
/// </summary>
public sealed class ComputerReadView
{
    public Guid Id { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    // Component IDs for editing
    public Guid RamId { get; set; }
    public Guid StorageId { get; set; }
    public Guid ProcessorId { get; set; }
    public Guid GpuId { get; set; }
    public Guid MainBoardId { get; set; }
    public Guid PsuId { get; set; }
    public decimal WeightValue { get; set; }
    public string WeightUnit { get; set; } = string.Empty;

    // Descriptions for display
    public string RamDescription { get; set; } = string.Empty;
    public string StorageDescription { get; set; } = string.Empty;
    public string ProcessorDescription { get; set; } = string.Empty;
    public string GpuDescription { get; set; } = string.Empty;
    public string MainBoardPorts { get; set; } = string.Empty;
    public string MainBoardDescription { get; set; } = string.Empty;
    public string PsuDescription { get; set; } = string.Empty;
    public string WeightDescription { get; set; } = string.Empty;
}
