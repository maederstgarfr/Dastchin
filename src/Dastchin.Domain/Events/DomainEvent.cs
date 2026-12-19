namespace Dastchin.Domain.Events;

/// <summary>
/// Base class for domain events.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    public DateTimeOffset OccurredOn { get; init; } =
        DateTimeOffset.UtcNow;
}