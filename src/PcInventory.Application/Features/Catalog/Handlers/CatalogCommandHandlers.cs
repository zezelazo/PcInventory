using MediatR;
using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Common;
using PcInventory.Application.Events;
using PcInventory.Application.Features.Catalog.Commands;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Features.Catalog.Handlers;

public sealed class CreateCatalogEntityHandler<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : IRequestHandler<CreateCatalogEntityCommand<TEntity, TCreateRequest>, Result<Guid>>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;
    private readonly ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> _mapper;

    public CreateCatalogEntityHandler(
        ICatalogRepository<TEntity> repository,
        ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(CreateCatalogEntityCommand<TEntity, TCreateRequest> request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Create(request.Data);
        entity.AddDomainEvent(new CatalogChangedEvent<TEntity>());
        _repository.Add(entity);
        await _repository.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(entity.Id);
    }
}

public sealed class UpdateCatalogEntityHandler<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : IRequestHandler<UpdateCatalogEntityCommand<TEntity, TUpdateRequest>, Result>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;
    private readonly ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> _mapper;

    public UpdateCatalogEntityHandler(
        ICatalogRepository<TEntity> repository,
        ICatalogEntityMapper<TEntity, TDto, TCreateRequest, TUpdateRequest> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result> Handle(UpdateCatalogEntityCommand<TEntity, TUpdateRequest> request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        
        if (entity is null)
            return Result.NotFound("Entity not found");

        _mapper.Update(entity, request.Data);
        entity.AddDomainEvent(new CatalogChangedEvent<TEntity>());
        await _repository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

public sealed class DeleteCatalogEntityHandler<TEntity>
    : IRequestHandler<DeleteCatalogEntityCommand<TEntity>, Result>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly ICatalogRepository<TEntity> _repository;

    public DeleteCatalogEntityHandler(ICatalogRepository<TEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(DeleteCatalogEntityCommand<TEntity> request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        
        if (entity is null)
            return Result.NotFound("Entity not found");

        entity.AddDomainEvent(new CatalogChangedEvent<TEntity>());
        _repository.Remove(entity);
        await _repository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
