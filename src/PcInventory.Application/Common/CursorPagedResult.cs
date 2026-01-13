namespace PcInventory.Application.Common;

public sealed class CursorPagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public string? NextCursor { get; }
    public bool HasMore { get; }
    public int PageSize { get; }

    public CursorPagedResult(IReadOnlyList<T> items, string? nextCursor, bool hasMore, int pageSize)
    {
        Items = items;
        NextCursor = nextCursor;
        HasMore = hasMore;
        PageSize = pageSize;
    }
}
