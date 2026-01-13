using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.ReadModels;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed class SearchComputersHandler : IRequestHandler<SearchComputersQuery, Result<CursorPagedResult<ComputerReadDto>>>
{
    private readonly IInventoryDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public SearchComputersHandler(IInventoryDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<CursorPagedResult<ComputerReadDto>>> Handle(SearchComputersQuery request, CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var cursor = ComputerCursor.Decode(request.Cursor);

        IQueryable<ComputerReadView> query = _db.ComputerReadViews.AsNoTracking();

        if (!_currentUser.IsAdmin)
        {
            if (_currentUser.UserId is null)
                return Result<CursorPagedResult<ComputerReadDto>>.Unauthorized("User not authenticated");

            query = query.Where(c => c.CreatedByUserId == _currentUser.UserId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.ProcessorFilter))
        {
            var filter = EscapeLikePattern(request.ProcessorFilter.Trim().ToUpperInvariant());
            query = query.Where(c => EF.Functions.Like(c.ProcessorDescription.ToUpper(), $"%{filter}%"));
        }

        if (!string.IsNullOrWhiteSpace(request.GpuFilter))
        {
            var filter = EscapeLikePattern(request.GpuFilter.Trim().ToUpperInvariant());
            query = query.Where(c => EF.Functions.Like(c.GpuDescription.ToUpper(), $"%{filter}%"));
        }

        if (request.MinRamCapacity.HasValue)
        {
            var capacity = request.MinRamCapacity.Value;
            query = query.Where(c =>
                EF.Functions.Like(c.RamDescription, $"{capacity}%") ||
                EF.Functions.Like(c.RamDescription, $"% {capacity}%"));
        }

        if (!string.IsNullOrWhiteSpace(request.RamUnit))
        {
            var unit = EscapeLikePattern(request.RamUnit.Trim().ToUpperInvariant());
            query = query.Where(c => EF.Functions.Like(c.RamDescription.ToUpper(), $"% {unit}"));
        }

        if (cursor is not null)
        {
            query = query.Where(c =>
                c.CreatedAt < cursor.CreatedAt ||
                (c.CreatedAt == cursor.CreatedAt && c.Id.CompareTo(cursor.Id) < 0));
        }

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Take(pageSize + 1)
            .ToDto()
            .ToListAsync(cancellationToken);

        var hasMore = items.Count > pageSize;
        if (hasMore)
            items.RemoveAt(items.Count - 1);

        var nextCursor = hasMore && items.Count > 0
            ? new ComputerCursor(items[^1].CreatedAt, items[^1].Id).Encode()
            : null;

        return Result<CursorPagedResult<ComputerReadDto>>.Success(
            new CursorPagedResult<ComputerReadDto>(items, nextCursor, hasMore, pageSize));
    }

    /// <summary>
    /// Escapes SQL LIKE pattern special characters to prevent SQL injection.
    /// Characters escaped: % (wildcard), _ (single char wildcard), [ (bracket)
    /// </summary>
    private static string EscapeLikePattern(string input)
    {
        return input
            .Replace("[", "[[]")
            .Replace("%", "[%]")
            .Replace("_", "[_]");
    }
}
