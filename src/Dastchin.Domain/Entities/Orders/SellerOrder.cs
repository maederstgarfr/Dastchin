using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Orders;

/// <summary>
/// Represents an order assigned to a specific seller.
/// </summary>
public sealed class SellerOrder : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    public Guid OrderId { get; private set; }

    public Guid StoreId { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public Address ShippingAddress { get; private set; } = null!;

    public Money Subtotal { get; private set; } = new(0);

    public Money ShippingCost { get; private set; } = new(0);

    public Money TotalAmount { get; private set; } = new(0);

    public SellerOrderStatus Status { get; private set; }

    public string? ShippingProvider { get; private set; }

    public string? TrackingCode { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ShippedAt { get; private set; }

    public DateTimeOffset? DeliveredAt { get; private set; }

    // Create a seller-specific order
    public SellerOrder(
        Guid orderId,
        Guid storeId,
        Address shippingAddress,
        Money shippingCost)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(orderId));

        if (storeId == Guid.Empty)
            throw new ArgumentException("Store ID cannot be empty.", nameof(storeId));

        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(shippingCost);

        if (shippingCost.Amount < 0)
            throw new ArgumentException("Shipping cost cannot be negative.");

        OrderId = orderId;
        StoreId = storeId;
        ShippingAddress = shippingAddress;
        ShippingCost = shippingCost;

        Status = SellerOrderStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;

        RecalculateTotal();
    }

    // Add a product snapshot to the seller order
    public void AddItem(
        Guid productId,
        Guid? productVariantId,
        string productName,
        string? sku,
        Money unitPrice,
        int quantity)
    {
        EnsureStatus(SellerOrderStatus.Pending);

        var item = new OrderItem(
            productId,
            productVariantId,
            productName,
            sku,
            unitPrice,
            quantity);

        _items.Add(item);
        RecalculateTotal();
    }

    // Change the quantity of an existing item
    public void ChangeItemQuantity(Guid itemId, int quantity)
    {
        EnsureStatus(SellerOrderStatus.Pending);

        var item = _items.FirstOrDefault(x => x.Id == itemId)
            ?? throw new InvalidOperationException("Order item was not found.");

        item.ChangeQuantity(quantity);
        RecalculateTotal();
    }

    // Remove an item from the seller order
    public void RemoveItem(Guid itemId)
    {
        EnsureStatus(SellerOrderStatus.Pending);

        var item = _items.FirstOrDefault(x => x.Id == itemId)
            ?? throw new InvalidOperationException("Order item was not found.");

        _items.Remove(item);
        RecalculateTotal();
    }

    // Start processing the seller order
    public void StartProcessing()
    {
        EnsureStatus(SellerOrderStatus.Pending);

        if (_items.Count == 0)
            throw new InvalidOperationException("An empty order cannot be processed.");

        Status = SellerOrderStatus.Processing;
    }

    // Mark the seller order as shipped
    public void Ship(string shippingProvider, string trackingCode)
    {
        EnsureStatus(SellerOrderStatus.Processing);

        ArgumentException.ThrowIfNullOrWhiteSpace(shippingProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingCode);

        ShippingProvider = shippingProvider.Trim();
        TrackingCode = trackingCode.Trim();

        Status = SellerOrderStatus.Shipped;
        ShippedAt = DateTimeOffset.UtcNow;
    }

    // Mark the seller order as delivered
    public void MarkAsDelivered()
    {
        EnsureStatus(SellerOrderStatus.Shipped);

        Status = SellerOrderStatus.Delivered;
        DeliveredAt = DateTimeOffset.UtcNow;
    }

    // Cancel the seller order before shipping
    public void Cancel()
    {
        if (Status != SellerOrderStatus.Pending &&
            Status != SellerOrderStatus.Processing)
        {
            throw new InvalidOperationException(
                "Only pending or processing orders can be cancelled.");
        }

        Status = SellerOrderStatus.Cancelled;
    }

    // Mark the seller order as returned
    public void MarkAsReturned()
    {
        EnsureStatus(SellerOrderStatus.Delivered);

        Status = SellerOrderStatus.Returned;
    }

    // Recalculate order totals
    private void RecalculateTotal()
    {
        var subtotal = _items.Sum(item => item.LineTotal.Amount);

        Subtotal = new Money(subtotal);
        TotalAmount = new Money(subtotal + ShippingCost.Amount);
    }

    // Validate the current seller order status
    private void EnsureStatus(SellerOrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Seller order must be in {expectedStatus} status.");
        }
    }
}