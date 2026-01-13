using MediatR;
using PcInventory.Application.Abstractions.Caching;

namespace PcInventory.Application.Events.Handlers;

public sealed class CatalogChangedHandler<TEntity> : INotificationHandler<CatalogChangedEvent<TEntity>>
    where TEntity : class
{
    private readonly ICatalogCacheService _cacheService;

    public CatalogChangedHandler(ICatalogCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public Task Handle(CatalogChangedEvent<TEntity> notification, CancellationToken cancellationToken)
    {
        _cacheService.Invalidate<TEntity>();
        return Task.CompletedTask;
    }
}
