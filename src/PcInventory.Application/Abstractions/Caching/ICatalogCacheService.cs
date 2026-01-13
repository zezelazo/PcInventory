namespace PcInventory.Application.Abstractions.Caching;

public interface ICatalogCacheService
{
    Task<IReadOnlyList<TDto>> GetOrCreateListAsync<TEntity, TDto>(
        Func<Task<IReadOnlyList<TDto>>> factory,
        CancellationToken ct = default) where TEntity : class;

    Task<TDto?> GetOrCreateItemAsync<TEntity, TDto>(
        Guid id,
        Func<Task<TDto?>> factory,
        CancellationToken ct = default) where TEntity : class;

    void Invalidate<TEntity>() where TEntity : class;
}
