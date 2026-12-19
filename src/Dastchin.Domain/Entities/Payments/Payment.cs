using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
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

    // Create a new payment attempt
    public Payment(
        Guid orderId,
        Money amount,
        string provider)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(orderId));

        ArgumentNullException.ThrowIfNull(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);

        if (amount.Amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        OrderId = orderId;
        Amount = amount;
        Provider = provider.Trim();

        Status = PaymentStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Store the payment gateway authority
    public void SetAuthority(string authority)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(authority);

        Authority = authority.Trim();
    }

    // Mark the payment as successful
    public void MarkAsSuccessful(string transactionId)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId);

        Status = PaymentStatus.Successful;
        TransactionId = transactionId.Trim();
        FailureReason = null;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    // Mark the payment as failed
    public void MarkAsFailed(string reason)
    {
        EnsurePending();
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        Status = PaymentStatus.Failed;
        FailureReason = reason.Trim();
        CompletedAt = DateTimeOffset.UtcNow;
    }

    // Mark the payment as refunded
    // Mark the payment as refunded
    public void MarkAsRefunded()
    {
        if (Status != PaymentStatus.Successful)
        {
            throw new InvalidOperationException(
                "Only successful payments can be refunded.");
        }

        Status = PaymentStatus.Refunded;
        RefundedAt = DateTimeOffset.UtcNow;
    }

    // Ensure the payment is still pending
    private void EnsurePending()
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending payments can be updated.");
        }
    }
}