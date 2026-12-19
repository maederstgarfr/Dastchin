using Dastchin.Domain.Common;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a specific variation of a product.
/// </summary>
public sealed class ProductVariant : Entity
{
    public Guid ProductId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    //Unique code for each variant,
    // used for identification and warehouse management.
    public string SKU { get; private set; } = string.Empty;

    public Money Price { get; private set; } = null!;

    public int StockQuantity { get; private set; }

    public bool IsActive { get; private set; }

    // Create a new product variant
    public ProductVariant(
        Guid productId,
        string name,
        string sku,
        Money price,
        int stockQuantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));

        ProductId = productId;

        UpdateName(name);
        UpdateSKU(sku);
        ChangePrice(price);
        UpdateStock(stockQuantity);

        IsActive = true;
    }

    // Update variant name
    public void UpdateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }

    // Update variant SKU
    public void UpdateSKU(string sku)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        SKU = sku.Trim();
    }

    // Change variant price
    public void ChangePrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);

        if (price.Amount <= 0)
            throw new ArgumentException("Variant price must be greater than zero.");

        Price = price;
    }

    // Update variant stock
    public void UpdateStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        StockQuantity = quantity;
    }

    // Activate the variant
    public void Activate()
    {
        IsActive = true;
    }

    // Deactivate the variant
    public void Deactivate()
    {
        IsActive = false;
    }
}