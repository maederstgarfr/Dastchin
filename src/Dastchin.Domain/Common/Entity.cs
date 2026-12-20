
namespace Dastchin.Domain.Common;

/// <summary>
/// Base class for all domain entities.
/// </summary>
public abstract class Entity
{
    // Unique entity identifier.
    public Guid Id { get; protected set; }

    protected Entity()
    {
        // Generate a unique identifier.
        Id = Guid.NewGuid();
    }

    // Compare entities by identity.
    public override bool Equals(object? obj)
    {
        if (obj is not Entity other)
            return false;

        if (ReferenceEquals(this, obj))
            return true;

        if (GetType() != other.GetType())
            return false;

        return Id == other.Id;
    }

    // Generate a hash code from entity identity.
    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Id);
    }

    // Check entity equality.
    public static bool operator ==(Entity? left, Entity? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    // Check entity inequality.
    public static bool operator !=(Entity? left, Entity? right)
    {
        return !(left == right);
    }
}
