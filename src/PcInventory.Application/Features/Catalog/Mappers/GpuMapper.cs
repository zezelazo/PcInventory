using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Features.Catalog.Mappers;

public sealed class GpuMapper : ICatalogEntityMapper<Gpu, GpuDto, CreateGpuRequest, UpdateGpuRequest>
{
    public Gpu Create(CreateGpuRequest request) => new(request.Brand, request.Model, request.MemoryGb, request.Family);

    public void Update(Gpu entity, UpdateGpuRequest request) => entity.Update(request.Brand, request.Model, request.MemoryGb, request.Family);

    public GpuDto ToDto(Gpu entity) => new()
    {
        Id = entity.Id,
        Brand = entity.Brand,
        Model = entity.Model,
        MemoryGb = entity.MemoryGb,
        Family = entity.Family
    };
}
