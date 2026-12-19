using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.Events;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Payments;

/// <summary>
/// Represents a payment attempt for a customer order.
/// </summary>
public sealed class Payment : AggregateRoot
{
    public Guid OrderId { get; private set; }

    public Money Amount { get; private set; } = null!;

    public PaymentStatus Status { get; private set; }

    public string Provider { get; private set; } = string.Empty;

    public string? Authority { get; private set; }

    public string? TransactionId { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public DateTimeOffset? RefundedAt { get; private set; }

    private Payment()
    {
        // Required by EF Core.
    }

    public Payment(
        Guid orderId,
        Money amount,
        string provider)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException(
                "Order ID cannot be empty.",
                nameof(orderId));

        ArgumentNullException.ThrowIfNull(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);

        if (amount.Amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Payment amount must be greater than zero.");

        OrderId = orderId;
        Amount = amount;
        Provider = provider.Trim();

        Status = PaymentStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void SetAuthority(string authority)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(authority);

        if (!string.IsNullOrWhiteSpace(Authority))
            throw new InvalidOperationException(
                "Payment authority has already been assigned.");

        Authority = authority.Trim();
    }

    public void MarkAsSuccessful(string transactionId)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId);

        var normalizedTransactionId = transactionId.Trim();

        Status = PaymentStatus.Successful;
        TransactionId = normalizedTransactionId;
        FailureReason = null;
        CompletedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new PaymentSucceededEvent(
            Id,
            OrderId,
            Amount,
            normalizedTransactionId));
    }

    public void MarkAsFailed(string reason)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        var normalizedReason = reason.Trim();

        Status = PaymentStatus.Failed;
        FailureReason = normalizedReason;
        CompletedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new PaymentFailedEvent(
            Id,
            OrderId,
            normalizedReason));
    }

    public void MarkAsRefunded()
    {
        if (Status != PaymentStatus.Successful)
            throw new InvalidOperationException(
                "Only successful payments can be refunded.");

        Status = PaymentStatus.Refunded;
        RefundedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new PaymentRefundedEvent(
            Id,
            OrderId,
            Amount));
    }

    private void EnsurePending()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException(
                "Only pending payments can be updated.");
    }
}