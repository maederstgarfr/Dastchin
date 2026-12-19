namespace Dastchin.Application.DTOs.OrdersDto;

/// <summary>
/// Represents an item captured in an order.
/// </summary>
public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    Guid? ProductVariantId,
    string ProductName,
    string? SKU,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);