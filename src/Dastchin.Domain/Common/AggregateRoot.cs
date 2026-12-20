
using Dastchin.Domain.Events;

namespace Dastchin.Domain.Common;

/// <summary>
/// Base class for aggregate roots.
/// </summary>
public abstract class AggregateRoot : Entity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected AggregateRoot()
    {
    }

    // Expose domain events without allowing external modification.
    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
        _domainEvents.AsReadOnly();

    // Register a new domain event.
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    // Remove events after they have been processed.
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
