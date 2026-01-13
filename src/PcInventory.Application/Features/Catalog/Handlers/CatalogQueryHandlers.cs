using MediatR;
using PcInventory.Application.Abstractions.Caching;
using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using PcInventory.Application.Features.Catalog.Queries;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Features.Catalog.Handlers;

public sealed class GetCatalogEntityByIdHandler<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : IRequestHandler<GetCatalogEntityByIdQuery<TEntity, TDto>, Result<TDto>>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;
    private readonly ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> _mapper;

    public GetCatalogEntityByIdHandler(
        ICatalogRepository<TEntity> repository,
        ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<TDto>> Handle(GetCatalogEntityByIdQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (entity is null)
            return Result<TDto>.NotFound("Entity not found");

        return Result<TDto>.Success(_mapper.ToDto(entity));
    }
}

public sealed class ListCatalogEntitiesHandler<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : IRequestHandler<ListCatalogEntitiesQuery<TEntity, TDto>, Result<PagedResult<TDto>>>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;
    private readonly ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> _mapper;

    public ListCatalogEntitiesHandler(
        ICatalogRepository<TEntity> repository,
        ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<TDto>>> Handle(ListCatalogEntitiesQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 50 : request.PageSize;

        var total = await _repository.CountAsync(cancellationToken);
        var entities = await _repository.GetAllAsync((page - 1) * pageSize, pageSize, cancellationToken);
        var items = entities.Select(_mapper.ToDto).ToList();

        return Result<PagedResult<TDto>>.Success(new PagedResult<TDto>(items, total, page, pageSize));
    }
}

public sealed class GetCatalogLookupHandler<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : IRequestHandler<GetCatalogLookupQuery<TEntity, TDto>, Result<IReadOnlyList<TDto>>>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;
    private readonly ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> _mapper;
    private readonly ICatalogCacheService _cache;

    public GetCatalogLookupHandler(
        ICatalogRepository<TEntity> repository,
        ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> mapper,
        ICatalogCacheService cache)
    {
        _repository = repository;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<Result<IReadOnlyList<TDto>>> Handle(GetCatalogLookupQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        var take = request.Take is < 1 or > 500 ? 200 : request.Take;

        var result = await _cache.GetOrCreateListAsync<TEntity, TDto>(async () =>
        {
            var entities = await _repository.GetAllAsync(0, take, cancellationToken);
            return entities.Select(_mapper.ToDto).ToList();
        }, cancellationToken);

        return Result<IReadOnlyList<TDto>>.Success(result);
    }
}
