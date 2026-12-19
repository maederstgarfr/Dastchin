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

    public DateTimeOffset UpdatedAt { get; private set; }

    // Create a shopping cart for a customer
    public Cart(Guid customerId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Customer ID cannot be empty.",
                nameof(customerId));
        }

        CustomerId = customerId;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    // Add a product to the cart
    public void AddItem(
        Guid productId,
        Guid? productVariantId,
        int quantity)
    {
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

    // Change the quantity of a cart item
    public void ChangeItemQuantity(Guid cartItemId, int quantity)
    {
        var item = FindItem(cartItemId);

        item.ChangeQuantity(quantity);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Remove an item from the cart
    public void RemoveItem(Guid cartItemId)
    {
        var item = FindItem(cartItemId);

        _items.Remove(item);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Remove all items from the cart
    public void Clear()
    {
        if (_items.Count == 0)
            return;

        _items.Clear();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Find a cart item by its identifier
    private CartItem FindItem(Guid cartItemId)
    {
        if (cartItemId == Guid.Empty)
        {
            throw new ArgumentException(
                "Cart item ID cannot be empty.",
                nameof(cartItemId));
        }

        return _items.FirstOrDefault(item => item.Id == cartItemId)
            ?? throw new InvalidOperationException(
                "Cart item was not found.");
    }
}