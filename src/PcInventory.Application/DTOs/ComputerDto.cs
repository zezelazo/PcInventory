namespace PcInventory.Application.DTOs;

public sealed class ComputerDto
{
    public Guid Id { get; set; }

    public string Ram { get; set; } = string.Empty;
    public string Storage { get; set; } = string.Empty;
    public string MainBoard { get; set; } = string.Empty;
    public string Gpu { get; set; } = string.Empty;
    public string Processor { get; set; } = string.Empty;
    public string Psu { get; set; } = string.Empty;

    public decimal WeightKg { get; set; }
    public string WeightUnit { get; set; } = "kg";
}
