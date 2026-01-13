using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;

namespace PcInventory.Application.Features.MainBoards.Commands;

public sealed class UpdateMainBoardHandler : IRequestHandler<UpdateMainBoardCommand, Result>
{
    private readonly IInventoryDbContext _db;

    public UpdateMainBoardHandler(IInventoryDbContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(UpdateMainBoardCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.MainBoards.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (entity is null)
            return Result.NotFound("MainBoard not found");

        entity.Update(
            request.Brand,
            request.Model,
            request.Usb2Count,
            request.Usb3Count,
            request.UsbCCount,
            request.MaxRamGb);

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
