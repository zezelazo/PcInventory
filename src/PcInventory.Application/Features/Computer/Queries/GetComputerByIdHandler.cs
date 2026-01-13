using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.ReadModels;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed class GetComputerByIdHandler : IRequestHandler<GetComputerByIdQuery, Result<ComputerReadDto>>
{
    private readonly IInventoryDbContext _db;

    public GetComputerByIdHandler(IInventoryDbContext db) => _db = db;

    public async Task<Result<ComputerReadDto>> Handle(GetComputerByIdQuery request, CancellationToken cancellationToken)
    {
        var view = await _db.ComputerReadViews
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (view is null)
            return Result<ComputerReadDto>.NotFound("Computer not found");

        return Result<ComputerReadDto>.Success(view.ToDto());
    }
}
