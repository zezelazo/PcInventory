using MediatR;
using PcInventory.Application.Common;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Features.Catalog.Commands;

public sealed record CreateCatalogEntityCommand<TEntity, TCreateRequest>(TCreateRequest Data)
    : IRequest<Result<Guid>>
    where TEntity : BaseEntity, ICatalogEntity;

public sealed record UpdateCatalogEntityCommand<TEntity, TUpdateRequest>(Guid Id, TUpdateRequest Data)
    : IRequest<Result>
    where TEntity : BaseEntity, ICatalogEntity;

public sealed record DeleteCatalogEntityCommand<TEntity>(Guid Id)
    : IRequest<Result>
    where TEntity : BaseEntity, ICatalogEntity;
