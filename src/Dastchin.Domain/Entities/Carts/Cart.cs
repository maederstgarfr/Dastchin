using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Carts;

/// <summary>
/// Represents a customer's shopping cart.
/// </summary>
public sealed class Cart : AggregateRoot
{
    private readonly List<CartItem> _items = [];

    public Guid CustomerId { get; private set; }

    public IReadOnlyCollection<CartItem> Items =>
        _items.AsReadOnly();

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    // Create a new shopping cart
    public Cart(Guid customerId)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException(
                "Customer ID cannot be empty.", nameof(customerId));

        CustomerId = customerId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Add an item to the cart
    public void AddItem(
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

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity));

        var existingItem = _items.FirstOrDefault(item =>
            item.ProductId == productId &&
            item.ProductVariantId == productVariantId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new CartItem(
                productId,
                productVariantId,
                quantity));
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change an item's quantity
    public void ChangeItemQuantity(Guid itemId, int quantity)
    {
        var item = FindItem(itemId);
        item.ChangeQuantity(quantity);

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Remove an item from the cart
    public void RemoveItem(Guid itemId)
    {
        var item = FindItem(itemId);

        _items.Remove(item);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Clear all cart items
    public void Clear()
    {
        if (_items.Count == 0)
            return;

        _items.Clear();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Find a cart item
    private CartItem FindItem(Guid itemId)
    {
        if (itemId == Guid.Empty)
            throw new ArgumentException(
                "Item ID cannot be empty.", nameof(itemId));

        return _items.FirstOrDefault(item => item.Id == itemId)
            ?? throw new InvalidOperationException(
                "Cart item was not found.");
    }
}