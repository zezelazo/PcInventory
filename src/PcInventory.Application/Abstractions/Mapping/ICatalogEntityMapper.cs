using PcInventory.Domain.Common;

namespace PcInventory.Application.Abstractions.Mapping;

public interface ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest>
    where TEntity : BaseEntity, ICatalogEntity
{
    TEntity Create(TCreateRequest request);
    void Update(TEntity entity, TUpdateRequest request);
    TDto ToDto(TEntity entity);
}
