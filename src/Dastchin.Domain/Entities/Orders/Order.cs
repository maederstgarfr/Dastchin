using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.Events;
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

    private Order()
    {
        // Required by EF Core.
    }

    public Order(Guid customerId, string orderNumber, Money totalAmount)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException(
                "Customer ID cannot be empty.",
                nameof(customerId));

        ArgumentException.ThrowIfNullOrWhiteSpace(orderNumber);
        ArgumentNullException.ThrowIfNull(totalAmount);

        if (totalAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(totalAmount),
                "Order total must be greater than zero.");

        CustomerId = customerId;
        OrderNumber = orderNumber.Trim();
        TotalAmount = totalAmount;

        Status = OrderStatus.PendingPayment;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsPaid()
    {
        EnsureStatus(OrderStatus.PendingPayment);

        Status = OrderStatus.Paid;
        PaidAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new OrderPaidEvent(Id, CustomerId));
    }

    public void MarkAsPartiallyFulfilled()
    {
        EnsureStatus(OrderStatus.Paid);

        Status = OrderStatus.PartiallyFulfilled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        if (Status is not (
            OrderStatus.Paid or
            OrderStatus.PartiallyFulfilled))
        {
            throw new InvalidOperationException(
                "Only paid or partially fulfilled orders can be completed.");
        }

        Status = OrderStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new OrderCompletedEvent(Id, CustomerId));
    }

    public void Cancel()
    {
        EnsureStatus(OrderStatus.PendingPayment);

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new OrderCancelledEvent(Id, CustomerId));
    }

    public void MarkAsRefunded()
    {
        if (Status is not (
            OrderStatus.Paid or
            OrderStatus.PartiallyFulfilled or
            OrderStatus.Completed))
        {
            throw new InvalidOperationException(
                "This order cannot be refunded in its current status.");
        }

        Status = OrderStatus.Refunded;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new OrderRefundedEvent(Id, CustomerId));
    }

    private void EnsureStatus(OrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Order must be in {expectedStatus} status.");
        }
    }
}