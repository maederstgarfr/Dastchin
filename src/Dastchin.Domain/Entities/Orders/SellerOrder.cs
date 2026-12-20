using Dastchin.Domain.Common;
using Dastchin.Domain.Entities.Carts;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;


namespace Dastchin.Domain.Entities.Orders;

/// <summary>
/// Represents the portion of an order handled by one seller.
/// </summary>
public sealed class SellerOrder : AggregateRoot
{
    // Private constructor for EF Core materialization.
    private SellerOrder()
    {
    }
    private readonly List<OrderItem> _items = [];

    public Guid OrderId { get; private set; }

    public Guid StoreId { get; private set; }

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public Address ShippingAddress { get; private set; } = null!;

    public Money Subtotal { get; private set; } = null!;

    public ShippingInfo Shipping { get; private set; } = null!;

    public Money TotalAmount { get; private set; } = null!;

    public SellerOrderStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Create a seller order
    public SellerOrder(
        Guid orderId,
        Guid storeId,
        Address shippingAddress,
        Money shippingCost)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException(
                "Order ID cannot be empty.", nameof(orderId));

        if (storeId == Guid.Empty)
            throw new ArgumentException(
                "Store ID cannot be empty.", nameof(storeId));

        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(shippingCost);

        if (shippingCost.Amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(shippingCost));

        OrderId = orderId;
        StoreId = storeId;
        ShippingAddress = shippingAddress;

        Subtotal = new Money(0);
        Shipping = new ShippingInfo(shippingCost);
        TotalAmount = shippingCost;

        Status = SellerOrderStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Add an item to the seller order
    public void AddItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (Status != SellerOrderStatus.Pending)
            throw new InvalidOperationException(
                "Items can only be added to pending orders.");

        if (_items.Any(i => i.Id == item.Id))
            throw new InvalidOperationException(
                "This order item already exists.");

        _items.Add(item);
        RecalculateTotals();
    }

    // Change an order item's quantity
    public void ChangeItemQuantity(Guid itemId, int quantity)
    {
        EnsurePending();

        FindItem(itemId).ChangeQuantity(quantity);
        RecalculateTotals();
    }

    // Remove an order item
    public void RemoveItem(Guid itemId)
    {
        EnsurePending();

        var item = FindItem(itemId);
        _items.Remove(item);

        RecalculateTotals();
    }

    // Update shipping cost
    public void ChangeShippingCost(Money shippingCost)
    {
        EnsurePending();
        ArgumentNullException.ThrowIfNull(shippingCost);

        if (shippingCost.Amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(shippingCost));

        Shipping = new ShippingInfo(
            shippingCost,
            Shipping.Provider,
            Shipping.TrackingCode);

        RecalculateTotals();
    }

    // Start processing the seller order
    public void StartProcessing()
    {
        EnsurePending();

        if (_items.Count == 0)
            throw new InvalidOperationException(
                "An order must contain at least one item.");

        Status = SellerOrderStatus.Processing;
    }

    // Ship the seller order
    public void Ship(string provider, string trackingCode)
    {
        if (Status != SellerOrderStatus.Processing)
            throw new InvalidOperationException(
                "Only processing orders can be shipped.");

        Shipping = Shipping
            .SetTracking(provider, trackingCode)
            .MarkAsShipped();

        Status = SellerOrderStatus.Shipped;
    }

    // Mark the seller order as delivered
    public void MarkAsDelivered()
    {
        if (Status != SellerOrderStatus.Shipped)
            throw new InvalidOperationException(
                "Only shipped orders can be delivered.");

        Shipping = Shipping.MarkAsDelivered();
        Status = SellerOrderStatus.Delivered;
    }

    // Cancel the seller order
    public void Cancel()
    {
        if (Status != SellerOrderStatus.Pending &&
            Status != SellerOrderStatus.Processing)
        {
            throw new InvalidOperationException(
                "This seller order cannot be cancelled.");
        }

        Status = SellerOrderStatus.Cancelled;
    }

    // Mark the seller order as returned
    public void MarkAsReturned()
    {
        if (Status != SellerOrderStatus.Delivered)
            throw new InvalidOperationException(
                "Only delivered orders can be returned.");

        Status = SellerOrderStatus.Returned;
    }

    // Recalculate order totals
    private void RecalculateTotals()
    {
        var subtotal = _items.Sum(item => item.LineTotal.Amount);

        Subtotal = new Money(subtotal);
        TotalAmount = new Money(
            subtotal + Shipping.ShippingCost.Amount);
    }

    // Find an order item
    private OrderItem FindItem(Guid itemId)
    {
        return _items.FirstOrDefault(item => item.Id == itemId)
            ?? throw new InvalidOperationException(
                "Order item was not found.");
    }

    // Ensure the order is pending
    private void EnsurePending()
    {
        if (Status != SellerOrderStatus.Pending)
            throw new InvalidOperationException(
                "Only pending orders can be modified.");
    }
}