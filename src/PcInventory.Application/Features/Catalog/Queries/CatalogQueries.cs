using MediatR;
using PcInventory.Application.Common;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Features.Catalog.Queries;

public sealed record GetCatalogEntityByIdQuery<TEntity, TDto>(Guid Id)
    : IRequest<Result<TDto>>
    where TEntity : BaseEntity, ICatalogEntity;

public sealed record ListCatalogEntitiesQuery<TEntity, TDto>(int Page = 1, int PageSize = 50)
    : IRequest<Result<PagedResult<TDto>>>
    where TEntity : BaseEntity, ICatalogEntity;

/// <summary>
/// Query for lookup endpoints with caching support.
/// </summary>
public sealed record GetCatalogLookupQuery<TEntity, TDto>(int Take = 200)
    : IRequest<Result<IReadOnlyList<TDto>>>
    where TEntity : BaseEntity, ICatalogEntity;
