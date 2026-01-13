using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Domain.Common;

namespace PcInventory.Infrastructure.Persistence.Repositories;

public sealed class CatalogRepository<TEntity> : ICatalogRepository<TEntity>
    where TEntity : BaseEntity, ICatalogEntity
{
    private readonly InventoryDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public CatalogRepository(InventoryDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public void Add(TEntity entity) => _dbSet.Add(entity);

    public void Remove(TEntity entity) => _dbSet.Remove(entity);

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<TEntity?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .OrderBy(e => e.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().CountAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
