namespace Dastchin.Application.DTOs.CartDto;

/// <summary>
/// Represents an item in a shopping cart.
/// </summary>
public sealed record CartItemDto(
    Guid Id,
    Guid ProductId,
    Guid? ProductVariantId,
    int Quantity);