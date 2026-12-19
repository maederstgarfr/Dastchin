namespace Dastchin.Domain.Events;

/// <summary>
/// Represents store-related domain events.
/// </summary>
public sealed record StoreApprovedEvent(
    Guid StoreId,
    Guid OwnerId) : DomainEvent;