using Dastchin.Domain.Common;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Orders;

/// <summary>
/// Represents a product item captured at purchase time.
/// </summary>
public sealed class OrderItem : Entity
{
    // Private constructor for EF Core materialization.
    private OrderItem()
    {
    }
    public Guid ProductId { get; private set; }

    public Guid? ProductVariantId { get; private set; }

    public string ProductName { get; private set; } = string.Empty;

    public string? SKU { get; private set; }

    public Money UnitPrice { get; private set; } = null!;

    public int Quantity { get; private set; }

    public Money LineTotal { get; private set; } = null!;

    // Create an order item snapshot
    internal OrderItem(
        Guid productId,
        Guid? productVariantId,
        string productName,
        string? sku,
        Money unitPrice,
        int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));

        if (productVariantId == Guid.Empty)
            throw new ArgumentException("Variant ID cannot be empty.", nameof(productVariantId));

        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentNullException.ThrowIfNull(unitPrice);

        if (unitPrice.Amount <= 0)
            throw new ArgumentException("Unit price must be greater than zero.");

        ProductId = productId;
        ProductVariantId = productVariantId;
        ProductName = productName.Trim();
        SKU = sku?.Trim();
        UnitPrice = unitPrice;

        ChangeQuantity(quantity);
    }

    // Update item quantity and line total
    internal void ChangeQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Quantity = quantity;
        LineTotal = new Money(UnitPrice.Amount * quantity);
    }
}