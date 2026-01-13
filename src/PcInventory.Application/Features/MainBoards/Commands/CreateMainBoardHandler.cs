using MediatR;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using MainBoardEntity = PcInventory.Domain.Entities.MainBoard;

namespace PcInventory.Application.Features.MainBoards.Commands;

public sealed class CreateMainBoardHandler : IRequestHandler<CreateMainBoardCommand, Result<Guid>>
{
    private readonly IInventoryDbContext _db;

    public CreateMainBoardHandler(IInventoryDbContext db)
    {
        _db = db;
    }

    public async Task<Result<Guid>> Handle(CreateMainBoardCommand request, CancellationToken cancellationToken)
    {
        var entity = new MainBoardEntity(
            request.Brand,
            request.Model,
            request.Usb2Count,
            request.Usb3Count,
            request.UsbCCount,
            request.MaxRamGb);

        _db.MainBoards.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(entity.Id);
    }
}
