using Dastchin.Application.DTOs.CartDto;
using CartEntity = Dastchin.Domain.Entities.Carts.Cart;
using CartItemEntity = Dastchin.Domain.Entities.Carts.CartItem;

namespace Dastchin.Application.Mappings.Cart;

/// <summary>
/// Maps Cart domain entities to DTOs.
/// </summary>
public static class CartMapper
{
    // Map a cart to its DTO
    public static CartDto ToDto(CartEntity cart)
    {
        ArgumentNullException.ThrowIfNull(cart);

        var items = cart.Items
            .Select(ToItemDto)
            .ToList();

        return new CartDto(
            cart.Id,
            cart.CustomerId,
            items,
            items.Sum(item => item.Quantity),
            cart.CreatedAt,
            cart.UpdatedAt);
    }

    // Map a cart item to its DTO
    private static CartItemDto ToItemDto(CartItemEntity item)
    {
        return new CartItemDto(
            item.Id,
            item.ProductId,
            item.ProductVariantId,
            item.Quantity);
    }
}