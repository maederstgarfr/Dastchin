namespace Dastchin.Application.DTOs.OrdersDto;

/// <summary>
/// Represents shipping information.
/// </summary>
public sealed record ShippingInfoDto(
    decimal ShippingCost,
    string? Provider,
    string? TrackingCode,
    DateTimeOffset? ShippedAt,
    DateTimeOffset? DeliveredAt);