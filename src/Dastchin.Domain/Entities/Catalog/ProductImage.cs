using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents an image belonging to a product.
/// </summary>
public sealed class ProductImage : Entity
{
    public Guid ProductId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public string? AltText { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsPrimary { get; private set; }

    // Create a new product image
    public ProductImage(
        Guid productId,
        string imageUrl,
        string? altText = null,
        int sortOrder = 0,
        bool isPrimary = false)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));

        ProductId = productId;

        UpdateImage(imageUrl, altText);
        UpdateSortOrder(sortOrder);

        IsPrimary = isPrimary;
    }

    // Update image information
    public void UpdateImage(string imageUrl, string? altText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imageUrl);

        ImageUrl = imageUrl.Trim();
        AltText = altText?.Trim();
    }

    // Update image display order
    public void UpdateSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(nameof(sortOrder));

        SortOrder = sortOrder;
    }

    // Mark this image as the primary image
    internal void SetAsPrimary()
    {
        IsPrimary = true;
    }

    // Remove primary image designation
    internal void RemovePrimaryDesignation()
    {
        IsPrimary = false;
    }
}