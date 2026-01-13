using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Features.Catalog.Mappers;

public sealed class RamMapper : ICatalogEntityMapper<Ram, RamDto, CreateRamRequest, UpdateRamRequest>
{
    public Ram Create(CreateRamRequest request) => new(request.Capacity, request.Unit);

    public void Update(Ram entity, UpdateRamRequest request) => entity.Update(request.Capacity, request.Unit);

    public RamDto ToDto(Ram entity) => new()
    {
        Id = entity.Id,
        Capacity = entity.Capacity,
        Unit = entity.Unit,
        Description = entity.Description
    };
}
