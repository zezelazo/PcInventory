using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PcInventory.Domain.Common;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Interceptors;

public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private string GetCurrentUser()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated == true)
            return user.Identity?.Name ?? "unknown";

        return "system";
    }

    private static void RecalculateComputedFields(BaseEntity entity)
    {
        // Keep these as explicit, side-effect-free operations
        if (entity is Ram ram) ram.RecalculateDescription();
        if (entity is Storage storage) storage.RecalculateDescription();
    }

    private void ApplyAudit(DbContext context)
    {
        var now = DateTime.UtcNow;
        var user = GetCurrentUser();

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SetCreatedAudit(user, now);
                RecalculateComputedFields(entry.Entity);
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.SetModifiedAudit(user, now);
                RecalculateComputedFields(entry.Entity);
            }
        }
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            ApplyAudit(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            ApplyAudit(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
