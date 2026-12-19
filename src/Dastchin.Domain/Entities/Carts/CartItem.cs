using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Carts;

/// <summary>
/// Represents a product item inside a shopping cart.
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
        ValidateProductId(productId);
        ValidateVariantId(productVariantId);
        ValidateQuantity(quantity);

        ProductId = productId;
        ProductVariantId = productVariantId;
        Quantity = quantity;
    }

    // Change the item quantity
    internal void ChangeQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        Quantity = quantity;
    }

    // Increase the item quantity
    internal void IncreaseQuantity(int quantity)
    {
        ValidateQuantity(quantity);

        Quantity = checked(Quantity + quantity);
    }

    // Validate the product identifier
    private static void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));
        }
    }

    // Validate the optional variant identifier
    private static void ValidateVariantId(Guid? productVariantId)
    {
        if (productVariantId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product variant ID cannot be empty.",
                nameof(productVariantId));
        }
    }

    // Validate the item quantity
    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");
        }
    }
}