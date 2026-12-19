using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Orders;

/// <summary>
/// Represents the main customer order.
/// </summary>
public sealed class Order : AggregateRoot
{
    public Guid CustomerId { get; private set; }

    public string OrderNumber { get; private set; } = string.Empty;

    public Money TotalAmount { get; private set; } = null!;

    public OrderStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? PaidAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    // Create a new customer order
    public Order(Guid customerId, string orderNumber, Money totalAmount)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));

        ArgumentException.ThrowIfNullOrWhiteSpace(orderNumber);
        ArgumentNullException.ThrowIfNull(totalAmount);

        if (totalAmount.Amount <= 0)
            throw new ArgumentException("Order total must be greater than zero.");

        CustomerId = customerId;
        OrderNumber = orderNumber.Trim();
        TotalAmount = totalAmount;

        Status = OrderStatus.PendingPayment;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Mark the order as paid
    public void MarkAsPaid()
    {
        EnsureStatus(OrderStatus.PendingPayment);

        Status = OrderStatus.Paid;
        PaidAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Mark the order as partially fulfilled
    public void MarkAsPartiallyFulfilled()
    {
        EnsureStatus(OrderStatus.Paid);

        Status = OrderStatus.PartiallyFulfilled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Complete the order
    public void Complete()
    {
        if (Status != OrderStatus.Paid &&
            Status != OrderStatus.PartiallyFulfilled)
        {
            throw new InvalidOperationException(
                "Only paid or partially fulfilled orders can be completed.");
        }

        Status = OrderStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Cancel an unpaid order
    public void Cancel()
    {
        EnsureStatus(OrderStatus.PendingPayment);

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Mark the order as refunded
    public void MarkAsRefunded()
    {
        if (Status != OrderStatus.Paid &&
            Status != OrderStatus.PartiallyFulfilled &&
            Status != OrderStatus.Completed)
        {
            throw new InvalidOperationException(
                "This order cannot be refunded in its current status.");
        }

        Status = OrderStatus.Refunded;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validate the current order status
    private void EnsureStatus(OrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Order must be in {expectedStatus} status.");
        }
    }
}