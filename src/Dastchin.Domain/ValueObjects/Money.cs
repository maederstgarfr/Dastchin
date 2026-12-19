namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Represents a monetary value in Iranian Rial.
/// </summary>
public sealed class Money : ValueObject
{
    // Store the amount in Rial
    public decimal Amount { get; }

    // Create a new monetary value
    public Money(decimal amount)
    {
        Amount = amount;
    }

    // Return values used for equality comparison
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
    }
}