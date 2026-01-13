namespace PcInventory.Application.Abstractions.Services;

public interface IMaterializedViewService
{
    Task RefreshComputersViewAsync(CancellationToken ct = default);
}
