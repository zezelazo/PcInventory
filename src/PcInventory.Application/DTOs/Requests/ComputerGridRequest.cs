namespace PcInventory.Application.DTOs.Requests;

public sealed record ComputerGridRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
    public string? SortField { get; init; }
    public string SortDirection { get; init; } = "desc";
    public IReadOnlyList<GridFilter>? Filters { get; init; }
}
