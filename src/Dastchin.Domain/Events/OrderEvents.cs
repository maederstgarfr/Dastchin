namespace Dastchin.Domain.Events;

/// <summary>
/// Represents order-related domain events.
/// </summary>
public sealed record OrderPaidEvent(
    Guid OrderId,
    Guid CustomerId) : DomainEvent;

/// <summary>
/// Represents a completed order.
/// </summary>
public sealed record OrderCompletedEvent(
    Guid OrderId,
    Guid CustomerId) : DomainEvent;

/// <summary>
/// Represents a cancelled order.
/// </summary>
public sealed record OrderCancelledEvent(
    Guid OrderId,
    Guid CustomerId) : DomainEvent;

/// <summary>
/// Represents a refunded order.
/// </summary>
public sealed record OrderRefundedEvent(
    Guid OrderId,
    Guid CustomerId) : DomainEvent;