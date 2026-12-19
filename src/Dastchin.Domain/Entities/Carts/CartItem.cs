using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Carts;

/// <summary>
/// Represents an item in a shopping cart.
/// </summary>
public sealed class CartItem : Entity
{
    public Guid ProductId { get; private set; }

    public Guid? ProductVariantId { get; private set; }

    public int Quantity { get; private set; }

    // Create a new cart item
    internal CartItem(
        Guid productId,
        Guid? productVariantId,
        int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.", nameof(productId));

        if (productVariantId == Guid.Empty)
            throw new ArgumentException(
                "Product variant ID cannot be empty.",
                nameof(productVariantId));

        ValidateQuantity(quantity);

        ProductId = productId;
        ProductVariantId = productVariantId;
        Quantity = quantity;
    }

    // Change item quantity
    internal void ChangeQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        Quantity = quantity;
    }

    // Increase item quantity
    internal void IncreaseQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        Quantity = checked(Quantity + quantity);
    }

    // Validate item quantity
    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");
    }
}