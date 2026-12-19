namespace Dastchin.Application.DTOs.CartDto;

/// <summary>
/// Represents a customer's shopping cart.
/// </summary>
public sealed record CartDto(
    Guid Id,
    Guid CustomerId,
    IReadOnlyList<CartItemDto> Items,
    int TotalItems,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);