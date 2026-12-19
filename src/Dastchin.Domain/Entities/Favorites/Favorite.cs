using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Favorites;

/// <summary>
/// Represents a customer's favorite product.
/// </summary>
public sealed class Favorite : AggregateRoot
{
    public Guid CustomerId { get; private set; }

    public Guid ProductId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Favorite()
    {
        // Required by EF Core.
    }

    public Favorite(Guid customerId, Guid productId)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException(
                "Customer ID cannot be empty.",
                nameof(customerId));

        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));

        CustomerId = customerId;
        ProductId = productId;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}