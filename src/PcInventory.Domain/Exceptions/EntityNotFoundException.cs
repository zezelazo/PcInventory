namespace PcInventory.Domain.Exceptions;

/// <summary>
/// Exception thrown when a requested entity is not found in the system.
/// </summary>
public sealed class EntityNotFoundException : DomainException
{
    public string EntityType { get; }
    public object? EntityId { get; }

    public EntityNotFoundException(string entityType, object? entityId = null)
        : base($"{entityType} with ID '{entityId}' was not found.", "ENTITY_NOT_FOUND")
    {
        EntityType = entityType;
        EntityId = entityId;
    }

    public EntityNotFoundException(string entityType, object? entityId, string message)
        : base(message, "ENTITY_NOT_FOUND")
    {
        EntityType = entityType;
        EntityId = entityId;
    }

    public static EntityNotFoundException For<TEntity>(object? id) where TEntity : class
    {
        return new EntityNotFoundException(typeof(TEntity).Name, id);
    }
}
