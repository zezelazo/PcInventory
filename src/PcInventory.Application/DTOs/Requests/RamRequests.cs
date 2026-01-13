namespace PcInventory.Application.DTOs.Requests;

public sealed record CreateRamRequest(int Capacity, string Unit);
public sealed record UpdateRamRequest(int Capacity, string Unit);
