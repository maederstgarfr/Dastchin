using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents an image belonging to a product.
/// </summary>
public sealed class ProductImage : Entity
{
    // Private constructor for EF Core materialization.
    private ProductImage()
    {
    }
    public Guid ProductId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public string? AltText { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsPrimary { get; private set; }

    // Create a new product image
    internal ProductImage(
        Guid productId,
        string imageUrl,
        string? altText,
        int sortOrder,
        bool isPrimary)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.", nameof(productId));

        ProductId = productId;

        UpdateImage(imageUrl, altText);
        UpdateSortOrder(sortOrder);

        IsPrimary = isPrimary;
    }

    // Update image information
    internal void UpdateImage(string imageUrl, string? altText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imageUrl);

        var normalizedUrl = imageUrl.Trim();

        if (normalizedUrl.Length > 2048)
            throw new ArgumentException(
                "Image URL cannot exceed 2048 characters.",
                nameof(imageUrl));

        if (altText?.Length > 300)
            throw new ArgumentException(
                "Alt text cannot exceed 300 characters.",
                nameof(altText));

        ImageUrl = normalizedUrl;

        AltText = string.IsNullOrWhiteSpace(altText)
            ? null
            : altText.Trim();
    }

    // Change image display order
    internal void UpdateSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(
                nameof(sortOrder),
                "Sort order cannot be negative.");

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