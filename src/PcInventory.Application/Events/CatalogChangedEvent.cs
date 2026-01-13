using MediatR;
using PcInventory.Domain.Common;

namespace PcInventory.Application.Events;

/// <summary>
/// Evento publicado cuando un catálogo cambia (create/update/delete).
/// </summary>
/// <typeparam name="TEntity">Tipo de entidad de catálogo.</typeparam>
public sealed record CatalogChangedEvent<TEntity>() : IDomainEvent where TEntity : class;
