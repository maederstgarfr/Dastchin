using Dastchin.Domain.Common;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a specific variation of a product.
/// </summary>
public sealed class ProductVariant : Entity
{
    // Private constructor for EF Core materialization.
    private ProductVariant()
    {
    }
    public Guid ProductId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string SKU { get; private set; } = string.Empty;

    public Money Price { get; private set; } = null!;

    public int StockQuantity { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsAvailable => IsActive && StockQuantity > 0;

    // Create a new product variant
    internal ProductVariant(
        Guid productId,
        string name,
        string sku,
        Money price,
        int stockQuantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.", nameof(productId));

        ProductId = productId;

        UpdateName(name);
        UpdateSKU(sku);
        ChangePrice(price);
        UpdateStock(stockQuantity);

        IsActive = true;
    }

    // Update variant name
    internal void UpdateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalized = name.Trim();

        if (normalized.Length > 150)
            throw new ArgumentException(
                "Variant name cannot exceed 150 characters.", nameof(name));

        Name = normalized;
    }

    // Update variant SKU
    // Update variant SKU
    internal void UpdateSKU(string sku)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        var normalized = sku.Trim().ToUpperInvariant();

        if (normalized.Length > 64)
            throw new ArgumentException(
                "SKU cannot exceed 64 characters.", nameof(sku));

        SKU = normalized;
    }

    // Change variant price
    internal void ChangePrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);

        if (price.Amount <= 0)
            throw new ArgumentException(
                "Variant price must be greater than zero.");

        Price = price;
    }

    // Update variant stock
    internal void UpdateStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity), "Stock quantity cannot be negative.");

        StockQuantity = quantity;
    }

    // Activate the variant
    internal void Activate()
    {
        IsActive = true;
    }

    // Deactivate the variant
    internal void Deactivate()
    {
        IsActive = false;
    }
}