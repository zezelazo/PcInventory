using MediatR;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Events;

public enum ChangeType
{
    Created,
    Updated,
    Deleted
}

/// <summary>
/// Evento publicado cuando un Computer cambia (create/update/delete).
/// </summary>
public sealed record ComputerChangedEvent(Guid ComputerId, ChangeType ChangeType) : IDomainEvent;
