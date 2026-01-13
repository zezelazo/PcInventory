namespace PcInventory.Application.DTOs.Requests;

public sealed record GridFilter
{
    public string Field { get; init; } = string.Empty;
    public string Operator { get; init; } = "contains"; // contains, equals, startsWith
    public string Value { get; init; } = string.Empty;
}
