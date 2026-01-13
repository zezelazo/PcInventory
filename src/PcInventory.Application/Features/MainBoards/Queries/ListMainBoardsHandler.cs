using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.MainBoards.Queries;

public sealed class ListMainBoardsHandler : IRequestHandler<ListMainBoardsQuery, Result<PagedResult<MainBoardDto>>>
{
    private readonly IInventoryDbContext _db;

    public ListMainBoardsHandler(IInventoryDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<MainBoardDto>>> Handle(ListMainBoardsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 50 : request.PageSize;

        var query = _db.MainBoards.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Brand).ThenBy(x => x.Model)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MainBoardDto
            {
                Id = x.Id,
                Brand = x.Brand,
                Model = x.Model,
                Usb2Count = x.Usb2Count,
                Usb3Count = x.Usb3Count,
                UsbCCount = x.UsbCCount,
                MaxRamGb = x.MaxRamGb
            })
            .ToListAsync(cancellationToken);

        return Result<PagedResult<MainBoardDto>>.Success(new PagedResult<MainBoardDto>(items, total, page, pageSize));
    }
}
