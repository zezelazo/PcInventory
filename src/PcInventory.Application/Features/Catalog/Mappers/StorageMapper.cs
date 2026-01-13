using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Features.Catalog.Mappers;

public sealed class StorageMapper : ICatalogEntityMapper<Storage, StorageDto, CreateStorageRequest, UpdateStorageRequest>
{
    public Storage Create(CreateStorageRequest request) => new(request.Type, request.CapacityValue, request.CapacityUnit);

    public void Update(Storage entity, UpdateStorageRequest request) => entity.Update(request.Type, request.CapacityValue, request.CapacityUnit);

    public StorageDto ToDto(Storage entity) => new()
    {
        Id = entity.Id,
        Type = entity.Type,
        CapacityValue = entity.CapacityValue,
        CapacityUnit = entity.CapacityUnit,
        Description = entity.Description
    };
}
