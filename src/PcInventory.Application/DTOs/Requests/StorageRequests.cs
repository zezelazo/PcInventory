namespace PcInventory.Application.DTOs.Requests;

public sealed record CreateStorageRequest(string Type, int CapacityValue, string CapacityUnit);
public sealed record UpdateStorageRequest(string Type, int CapacityValue, string CapacityUnit);
