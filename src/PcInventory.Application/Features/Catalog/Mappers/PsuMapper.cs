using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Features.Catalog.Mappers;

public sealed class PsuMapper : ICatalogEntityMapper<Psu, PsuDto, CreatePsuRequest, UpdatePsuRequest>
{
    public Psu Create(CreatePsuRequest request) => new(request.Wattage);

    public void Update(Psu entity, UpdatePsuRequest request) => entity.Update(request.Wattage);

    public PsuDto ToDto(Psu entity) => new()
    {
        Id = entity.Id,
        Wattage = entity.Wattage
    };
}
