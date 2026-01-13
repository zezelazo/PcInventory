namespace PcInventory.Application.DTOs.Requests;

public sealed record CreateGpuRequest(string Brand, string Model, int MemoryGb, string Family);
public sealed record UpdateGpuRequest(string Brand, string Model, int MemoryGb, string Family);
