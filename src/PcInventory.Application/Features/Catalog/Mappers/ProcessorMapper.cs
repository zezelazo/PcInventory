using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Features.Catalog.Mappers;

public sealed class ProcessorMapper : ICatalogEntityMapper<Processor, ProcessorDto, CreateProcessorRequest, UpdateProcessorRequest>
{
    public Processor Create(CreateProcessorRequest request) => new(request.Brand, request.Model, request.Family, request.Speed);

    public void Update(Processor entity, UpdateProcessorRequest request) => entity.Update(request.Brand, request.Model, request.Family, request.Speed);

    public ProcessorDto ToDto(Processor entity) => new()
    {
        Id = entity.Id,
        Brand = entity.Brand,
        Model = entity.Model,
        Family = entity.Family,
        Speed = entity.Speed
    };
}
