namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Represents shipping information for a seller order.
/// </summary>
public sealed class ShippingInfo : ValueObject
{
    public string? Provider { get; }

    public string? TrackingCode { get; }

    public Money ShippingCost { get; }

    public DateTimeOffset? ShippedAt { get; }

    public DateTimeOffset? DeliveredAt { get; }

    // Create shipping information
    public ShippingInfo(
        Money shippingCost,
        string? provider = null,
        string? trackingCode = null,
        DateTimeOffset? shippedAt = null,
        DateTimeOffset? deliveredAt = null)
    {
        ArgumentNullException.ThrowIfNull(shippingCost);

        if (shippingCost.Amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(shippingCost));

        if (deliveredAt.HasValue && !shippedAt.HasValue)
            throw new ArgumentException(
                "Delivery requires a shipping date.");

        if (shippedAt.HasValue &&
            deliveredAt.HasValue &&
            deliveredAt.Value < shippedAt.Value)
        {
            throw new ArgumentException(
                "Delivery date cannot precede shipping date.");
        }

        ShippingCost = shippingCost;
        Provider = Normalize(provider);
        TrackingCode = Normalize(trackingCode);
        ShippedAt = shippedAt;
        DeliveredAt = deliveredAt;
    }

    // Set tracking information
    public ShippingInfo SetTracking(
        string provider,
        string trackingCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingCode);

        return new ShippingInfo(
            ShippingCost,
            provider,
            trackingCode,
            ShippedAt,
            DeliveredAt);
    }

    // Mark the shipment as shipped
    public ShippingInfo MarkAsShipped()
    {
        if (ShippedAt.HasValue)
            throw new InvalidOperationException(
                "Shipment has already been shipped.");

        return new ShippingInfo(
            ShippingCost,
            Provider,
            TrackingCode,
            DateTimeOffset.UtcNow);
    }

    // Mark the shipment as delivered
    public ShippingInfo MarkAsDelivered()
    {
        if (!ShippedAt.HasValue)
            throw new InvalidOperationException(
                "Shipment must be shipped before delivery.");

        if (DeliveredAt.HasValue)
            throw new InvalidOperationException(
                "Shipment has already been delivered.");

        return new ShippingInfo(
            ShippingCost,
            Provider,
            TrackingCode,
            ShippedAt,
            DateTimeOffset.UtcNow);
    }

    // Normalize optional text
    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Provider;
        yield return TrackingCode;
        yield return ShippingCost;
        yield return ShippedAt;
        yield return DeliveredAt;
    }
}