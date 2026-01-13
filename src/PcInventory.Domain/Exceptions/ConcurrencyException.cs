namespace PcInventory.Domain.Exceptions;

/// <summary>
/// Exception thrown when a concurrency conflict is detected during data operations.
/// </summary>
public sealed class ConcurrencyException : DomainException
{
    public string EntityType { get; }
    public object? EntityId { get; }

    public ConcurrencyException(string entityType, object? entityId = null)
        : base($"A concurrency conflict occurred while updating {entityType}. The record may have been modified by another user.", "CONCURRENCY_CONFLICT")
    {
        EntityType = entityType;
        EntityId = entityId;
    }

    public static ConcurrencyException For<TEntity>(object? id) where TEntity : class
    {
        return new ConcurrencyException(typeof(TEntity).Name, id);
    }
}
