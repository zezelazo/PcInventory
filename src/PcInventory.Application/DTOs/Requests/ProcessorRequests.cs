namespace PcInventory.Application.DTOs.Requests;

public sealed record CreateProcessorRequest(string Brand, string Model, string Family, string Speed);
public sealed record UpdateProcessorRequest(string Brand, string Model, string Family, string Speed);
