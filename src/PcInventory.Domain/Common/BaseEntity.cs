namespace PcInventory.Domain.Common;

public abstract class BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; protected set; } = Guid.NewGuid();

    // Optimistic concurrency (PostgreSQL xmin)
    public uint Version { get; private set; }

    // Audit fields
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public string? ModifiedBy { get; private set; }
    public DateTime? ModifiedAt { get; private set; }

    // Domain events
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    // Called by Infrastructure (interceptor). Keep as non-public setters.
    public void SetCreatedAudit(string user, DateTime date)
    {
        CreatedBy = user;
        CreatedAt = date;
    }

    public void SetModifiedAudit(string user, DateTime date)
    {
        ModifiedBy = user;
        ModifiedAt = date;
    }
}
