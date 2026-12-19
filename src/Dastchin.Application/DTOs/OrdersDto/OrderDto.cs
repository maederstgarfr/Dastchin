using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.OrdersDto;

/// <summary>
/// Represents the main customer order.
/// </summary>
public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string OrderNumber,
    decimal TotalAmount,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PaidAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<SellerOrderDto> SellerOrders);