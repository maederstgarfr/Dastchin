namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Represents shipping details for a seller order.
/// </summary>
public sealed class ShippingInfo : ValueObject
{
    public string? Provider { get; }

    public string? TrackingCode { get; }

    public Money ShippingCost { get; }

    public DateTimeOffset? ShippedAt { get; }

    public DateTimeOffset? DeliveredAt { get; }

    // Create shipping information
    public ShippingInfo(Money shippingCost)
    {
        ArgumentNullException.ThrowIfNull(shippingCost);

        if (shippingCost.Amount < 0)
            throw new ArgumentException("Shipping cost cannot be negative.");

        ShippingCost = shippingCost;
    }

    private ShippingInfo(
        string? provider,
        string? trackingCode,
        Money shippingCost,
        DateTimeOffset? shippedAt,
        DateTimeOffset? deliveredAt)
    {
        Provider = provider;
        TrackingCode = trackingCode;
        ShippingCost = shippingCost;
        ShippedAt = shippedAt;
        DeliveredAt = deliveredAt;
    }

    // Set shipping provider and tracking code
    public ShippingInfo SetTracking(string provider, string trackingCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingCode);

        if (DeliveredAt.HasValue)
            throw new InvalidOperationException(
                "Delivered shipping information cannot be changed.");

        return new ShippingInfo(
            provider.Trim(),
            trackingCode.Trim(),
            ShippingCost,
            ShippedAt,
            DeliveredAt);
    }

    // Mark the shipment as shipped
    public ShippingInfo MarkAsShipped()
    {
        if (ShippedAt.HasValue)
            throw new InvalidOperationException(
                "Shipment has already been marked as shipped.");

        return new ShippingInfo(
            Provider,
            TrackingCode,
            ShippingCost,
            DateTimeOffset.UtcNow,
            DeliveredAt);
    }

    // Mark the shipment as delivered
    public ShippingInfo MarkAsDelivered()
    {
        if (!ShippedAt.HasValue)
            throw new InvalidOperationException(
                "A shipment must be shipped before delivery.");

        if (DeliveredAt.HasValue)
            throw new InvalidOperationException(
                "Shipment has already been delivered.");

        return new ShippingInfo(
            Provider,
            TrackingCode,
            ShippingCost,
            ShippedAt,
            DateTimeOffset.UtcNow);
    }

    // Compare shipping information by value
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Provider;
        yield return TrackingCode;
        yield return ShippingCost;
        yield return ShippedAt;
        yield return DeliveredAt;
    }
}