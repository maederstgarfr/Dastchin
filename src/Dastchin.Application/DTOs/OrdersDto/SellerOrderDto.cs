
namespace Dastchin.Application.DTOs.OrdersDto;
using Dastchin.Application.DTOs.CommonDto;
using Dastchin.Domain.Enums;

/// <summary>
/// Represents an order handled by a seller.
/// </summary>
public sealed record SellerOrderDto(
    Guid Id,
    Guid OrderId,
    Guid StoreId,
    AddressDto ShippingAddress,
    IReadOnlyList<OrderItemDto> Items,
    decimal Subtotal,
    ShippingInfoDto Shipping,
    decimal TotalAmount,
    SellerOrderStatus Status,
    DateTimeOffset CreatedAt);