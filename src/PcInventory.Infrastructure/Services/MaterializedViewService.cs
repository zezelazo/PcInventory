using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Infrastructure.Persistence;

namespace PcInventory.Infrastructure.Services;

public sealed class MaterializedViewService : IMaterializedViewService
{
    private readonly InventoryDbContext _db;
    private static readonly SemaphoreSlim Semaphore = new(1, 1);

    public MaterializedViewService(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task RefreshComputersViewAsync(CancellationToken ct = default)
    {
        if (!await Semaphore.WaitAsync(TimeSpan.FromSeconds(5), ct))
        {
            return; // otro refresh en progreso
        }

        try
        {
            await _db.Database.ExecuteSqlRawAsync(
                "REFRESH MATERIALIZED VIEW CONCURRENTLY vw_computers_read", ct);
        }
        finally
        {
            Semaphore.Release();
        }
    }
}
