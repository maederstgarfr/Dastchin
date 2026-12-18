namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Base class for value objects.
/// </summary>
public abstract class ValueObject
{
    // Return values used for equality comparison
    protected abstract IEnumerable<object?> GetEqualityComponents();

    // Compare value objects by their components
    public override bool Equals(object? obj)
    {
        if (obj is not ValueObject other)
            return false;

        if (GetType() != other.GetType())
            return false;

        return GetEqualityComponents()
            .SequenceEqual(other.GetEqualityComponents());
    }

    // Generate a hash code from value components
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var component in GetEqualityComponents())
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

    // Check value equality
    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    // Check value inequality
    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !(left == right);
    }
}