using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.MainBoards.Queries;

public sealed class GetMainBoardByIdHandler : IRequestHandler<GetMainBoardByIdQuery, Result<MainBoardDetailDto>>
{
    private readonly IInventoryDbContext _db;

    public GetMainBoardByIdHandler(IInventoryDbContext db)
    {
        _db = db;
    }

    public async Task<Result<MainBoardDetailDto>> Handle(GetMainBoardByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _db.MainBoards
            .Include(x => x.SupportedCpus)
            .Include(x => x.SupportedGpus)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (entity is null)
            return Result<MainBoardDetailDto>.NotFound("MainBoard not found");

        var dto = new MainBoardDetailDto
        {
            Id = entity.Id,
            Brand = entity.Brand,
            Model = entity.Model,
            Usb2Count = entity.Usb2Count,
            Usb3Count = entity.Usb3Count,
            UsbCCount = entity.UsbCCount,
            MaxRamGb = entity.MaxRamGb,
            SupportedProcessorIds = entity.SupportedCpus.Select(c => c.ProcessorId).ToList(),
            SupportedGpuIds = entity.SupportedGpus.Select(g => g.GpuId).ToList()
        };

        return Result<MainBoardDetailDto>.Success(dto);
    }
}
