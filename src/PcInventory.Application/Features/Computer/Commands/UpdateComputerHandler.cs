using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;
using PcInventory.Application.Events;
using PcInventory.Domain.ValueObjects;

namespace PcInventory.Application.Features.Computer.Commands;

public sealed class UpdateComputerHandler : IRequestHandler<UpdateComputerCommand, Result>
{
    private readonly IInventoryDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public UpdateComputerHandler(IInventoryDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateComputerCommand request, CancellationToken cancellationToken)
    {
        var computer = await _db.Computers
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (computer is null)
            return Result.NotFound("Computer not found");

        // Authorization is handled by ComputerOwnerHandler policy
        // No duplicate check here

        computer.UpdateComponents(
            request.RamId,
            request.StorageId,
            request.MainBoardId,
            request.GpuId,
            request.PsuId,
            request.ProcessorId);

        computer.UpdateWeight(new Weight(request.WeightValue, request.WeightUnit));
        computer.AddDomainEvent(new ComputerChangedEvent(request.Id, ChangeType.Updated));

        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
