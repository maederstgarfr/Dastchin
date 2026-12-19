namespace Dastchin.Domain.Events;

/// <summary>
/// Represents review-related domain events.
/// </summary>
public sealed record ReviewPublishedEvent(
    Guid ReviewId,
    Guid ProductId,
    Guid CustomerId) : DomainEvent;

/// <summary>
/// Represents a rejected review.
/// </summary>
public sealed record ReviewRejectedEvent(
    Guid ReviewId,
    Guid ProductId,
    Guid CustomerId,
    string Reason) : DomainEvent;