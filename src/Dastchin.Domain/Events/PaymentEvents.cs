using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Events;

/// <summary>
/// Represents payment-related domain events.
/// </summary>
public sealed record PaymentSucceededEvent(
    Guid PaymentId,
    Guid OrderId,
    Money Amount,
    string TransactionId) : DomainEvent;

/// <summary>
/// Represents a failed payment.
/// </summary>
public sealed record PaymentFailedEvent(
    Guid PaymentId,
    Guid OrderId,
    string Reason) : DomainEvent;

/// <summary>
/// Represents a refunded payment.
/// </summary>
public sealed record PaymentRefundedEvent(
    Guid PaymentId,
    Guid OrderId,
    Money Amount) : DomainEvent;