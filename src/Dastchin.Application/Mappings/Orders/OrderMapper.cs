using Dastchin.Application.DTOs.OrdersDto;
using Dastchin.Application.Mappings.Common;
using Dastchin.Domain.Entities.Orders;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Application.Mappings.Orders;

/// <summary>
/// Maps order domain entities to DTOs.
/// </summary>
public static class OrderMapper
{
    // Map an order item
    public static OrderItemDto ToItemDto(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new OrderItemDto(
            item.Id,
            item.ProductId,
            item.ProductVariantId,
            item.ProductName,
            item.SKU,
            item.UnitPrice.Amount,
            item.Quantity,
            item.LineTotal.Amount);
    }

    // Map shipping information
    public static ShippingInfoDto ToShippingInfoDto(ShippingInfo shipping)
    {
        ArgumentNullException.ThrowIfNull(shipping);

        return new ShippingInfoDto(
            shipping.ShippingCost.Amount,
            shipping.Provider,
            shipping.TrackingCode,
            shipping.ShippedAt,
            shipping.DeliveredAt);
    }

    // Map a seller order
    public static SellerOrderDto ToSellerOrderDto(SellerOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new SellerOrderDto(
            order.Id,
            order.OrderId,
            order.StoreId,
            AddressMapper.ToDto(order.ShippingAddress),
            order.Items.Select(ToItemDto).ToList(),
            order.Subtotal.Amount,
            ToShippingInfoDto(order.Shipping),
            order.TotalAmount.Amount,
            order.Status,
            order.CreatedAt);
    }

    // Map the main order with its seller orders
    public static OrderDto ToOrderDto(
        Order order,
        IEnumerable<SellerOrder> sellerOrders)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(sellerOrders);

        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.OrderNumber,
            order.TotalAmount.Amount,
            order.Status,
            order.CreatedAt,
            order.PaidAt,
            order.UpdatedAt,
            sellerOrders.Select(ToSellerOrderDto).ToList());
    }
}