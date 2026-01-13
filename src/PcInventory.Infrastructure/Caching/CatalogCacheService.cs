using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using PcInventory.Application.Abstractions.Caching;

namespace PcInventory.Infrastructure.Caching;

public sealed class CatalogCacheService : ICatalogCacheService
{
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _ctsMap = new();
    private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(10);

    public CatalogCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<IReadOnlyList<TDto>> GetOrCreateListAsync<TEntity, TDto>(
        Func<Task<IReadOnlyList<TDto>>> factory,
        CancellationToken ct = default) where TEntity : class
    {
        var cacheKey = GetListKey<TEntity>();

        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<TDto>? cached) && cached is not null)
            return cached;

        var data = await factory();
        var cts = GetOrCreateCts<TEntity>();

        var options = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(Expiration)
            .AddExpirationToken(new CancellationChangeToken(cts.Token));

        _cache.Set(cacheKey, data, options);
        return data;
    }

    public async Task<TDto?> GetOrCreateItemAsync<TEntity, TDto>(
        Guid id,
        Func<Task<TDto?>> factory,
        CancellationToken ct = default) where TEntity : class
    {
        var cacheKey = GetItemKey<TEntity>(id);

        if (_cache.TryGetValue(cacheKey, out TDto? cached))
            return cached;

        var data = await factory();
        if (data is null) return default;

        var cts = GetOrCreateCts<TEntity>();

        var options = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(Expiration)
            .AddExpirationToken(new CancellationChangeToken(cts.Token));

        _cache.Set(cacheKey, data, options);
        return data;
    }

    public void Invalidate<TEntity>() where TEntity : class
    {
        var key = typeof(TEntity).Name;
        if (_ctsMap.TryRemove(key, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }
    }

    private CancellationTokenSource GetOrCreateCts<TEntity>() where TEntity : class
    {
        var key = typeof(TEntity).Name;
        return _ctsMap.GetOrAdd(key, _ => new CancellationTokenSource());
    }

    private static string GetListKey<TEntity>() => $"catalog_list_{typeof(TEntity).Name}";
    private static string GetItemKey<TEntity>(Guid id) => $"catalog_item_{typeof(TEntity).Name}_{id}";
}
