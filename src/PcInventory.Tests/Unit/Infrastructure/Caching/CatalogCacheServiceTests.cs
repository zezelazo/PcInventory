using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using PcInventory.Domain.Entities;
using PcInventory.Infrastructure.Caching;
using Xunit;

namespace PcInventory.Tests.Unit.Infrastructure.Caching;

public class CatalogCacheServiceTests
{
    private readonly IMemoryCache _memoryCache;
    private readonly CatalogCacheService _cacheService;

    public CatalogCacheServiceTests()
    {
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _cacheService = new CatalogCacheService(_memoryCache);
    }

    [Fact]
    public async Task GetOrCreateListAsync_WhenCacheEmpty_ShouldCallFactoryAndCache()
    {
        // Arrange
        var expectedData = new List<RamDto> { new() { Id = Guid.NewGuid() } };
        var factoryCallCount = 0;

        // Act
        var result = await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            factoryCallCount++;
            return expectedData;
        });

        // Assert
        result.Should().BeEquivalentTo(expectedData);
        factoryCallCount.Should().Be(1);
    }

    [Fact]
    public async Task GetOrCreateListAsync_WhenCacheHasData_ShouldNotCallFactory()
    {
        // Arrange
        var expectedData = new List<RamDto> { new() { Id = Guid.NewGuid() } };
        var factoryCallCount = 0;

        // First call to populate cache
        await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            factoryCallCount++;
            return expectedData;
        });

        // Act - Second call should use cache
        var result = await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            factoryCallCount++;
            return new List<RamDto>();
        });

        // Assert
        result.Should().BeEquivalentTo(expectedData);
        factoryCallCount.Should().Be(1);
    }

    [Fact]
    public async Task GetOrCreateItemAsync_WhenCacheEmpty_ShouldCallFactoryAndCache()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var expectedData = new RamDto { Id = itemId };
        var factoryCallCount = 0;

        // Act
        var result = await _cacheService.GetOrCreateItemAsync<Ram, RamDto>(itemId, async () =>
        {
            factoryCallCount++;
            return expectedData;
        });

        // Assert
        result.Should().BeEquivalentTo(expectedData);
        factoryCallCount.Should().Be(1);
    }

    [Fact]
    public async Task GetOrCreateItemAsync_WhenFactoryReturnsNull_ShouldReturnDefault()
    {
        // Arrange
        var itemId = Guid.NewGuid();

        // Act
        var result = await _cacheService.GetOrCreateItemAsync<Ram, RamDto>(itemId, async () => null);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Invalidate_ShouldClearCacheForEntity()
    {
        // Arrange
        var expectedData = new List<RamDto> { new() { Id = Guid.NewGuid() } };
        var newData = new List<RamDto> { new() { Id = Guid.NewGuid() } };
        var factoryCallCount = 0;

        // Populate cache
        await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            factoryCallCount++;
            return expectedData;
        });

        // Act
        _cacheService.Invalidate<Ram>();

        // Get again - should call factory
        var result = await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            factoryCallCount++;
            return newData;
        });

        // Assert
        result.Should().BeEquivalentTo(newData);
        factoryCallCount.Should().Be(2);
    }

    [Fact]
    public async Task Invalidate_ShouldNotAffectOtherEntityTypes()
    {
        // Arrange
        var ramData = new List<RamDto> { new() { Id = Guid.NewGuid() } };
        var storageData = new List<StorageDto> { new() { Id = Guid.NewGuid() } };
        var ramFactoryCount = 0;
        var storageFactoryCount = 0;

        // Populate both caches
        await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            ramFactoryCount++;
            return ramData;
        });
        await _cacheService.GetOrCreateListAsync<Storage, StorageDto>(async () =>
        {
            storageFactoryCount++;
            return storageData;
        });

        // Act - Invalidate only Ram
        _cacheService.Invalidate<Ram>();

        // Get both again
        await _cacheService.GetOrCreateListAsync<Ram, RamDto>(async () =>
        {
            ramFactoryCount++;
            return ramData;
        });
        await _cacheService.GetOrCreateListAsync<Storage, StorageDto>(async () =>
        {
            storageFactoryCount++;
            return storageData;
        });

        // Assert
        ramFactoryCount.Should().Be(2); // Called twice (initial + after invalidate)
        storageFactoryCount.Should().Be(1); // Called only once (cache still valid)
    }

    private record RamDto
    {
        public Guid Id { get; init; }
    }

    private record StorageDto
    {
        public Guid Id { get; init; }
    }
}
