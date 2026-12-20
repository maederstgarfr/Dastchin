using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.Events;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a product listed by a store.
/// </summary>
public sealed class Product : AggregateRoot
{
    // Private constructor for EF Core materialization.
    private Product()
    {
    }
    private readonly List<ProductVariant> _variants = [];
    private readonly List<ProductImage> _images = [];

    public Guid StoreId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid CategoryId { get; private set; }

    public ProductType Type { get; private set; }

    public ProductStatus Status { get; private set; }

    public bool HasVariants { get; private set; }

    public Money? Price { get; private set; }

    public int? StockQuantity { get; private set; }

    public IReadOnlyCollection<ProductVariant> Variants =>
        _variants.AsReadOnly();

    public IReadOnlyCollection<ProductImage> Images =>
        _images.AsReadOnly();

    public HandmadeProductDetails? HandmadeDetails { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsAvailable =>
        Status == ProductStatus.Published &&
        (HasVariants
            ? _variants.Any(v => v.IsActive && v.StockQuantity > 0)
            : StockQuantity > 0);

    // Create a new product
    public Product(
        Guid storeId,
        string name,
        ProductType type,
        Guid categoryId,
        bool hasVariants,
        Money? price = null,
        int? stockQuantity = null,
        string? description = null,
        HandmadeProductDetails? handmadeDetails = null)
    {
        if (storeId == Guid.Empty)
            throw new ArgumentException(
                "Store ID cannot be empty.", nameof(storeId));

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category ID cannot be empty.", nameof(categoryId));

        StoreId = storeId;
        CategoryId = categoryId;
        Type = type;
        HasVariants = hasVariants;

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedName = name.Trim();

        if (normalizedName.Length > 200)
            throw new ArgumentException(
                "Product name cannot exceed 200 characters.",
                nameof(name));

        if (description?.Length > 5000)
            throw new ArgumentException(
                "Product description cannot exceed 5000 characters.",
                nameof(description));

        Name = normalizedName;
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        if (Type == ProductType.Imported && handmadeDetails is not null)
            throw new InvalidOperationException(
                "Imported products cannot have handmade details.");

        HandmadeDetails = handmadeDetails;

        // Keep price and stock rules unchanged.
        if (hasVariants)
        {
            if (price is not null || stockQuantity.HasValue)
            {
                throw new ArgumentException(
                    "Products with variants cannot have a base price or stock.");
            }

            Price = null;
            StockQuantity = null;
        }
        else
        {
            ValidatePrice(price);
            ValidateStock(stockQuantity);

            Price = price;
            StockQuantity = stockQuantity;
        }

        Status = ProductStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Update product information
    public void UpdateInfo(string name, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedName = name.Trim();

        if (normalizedName.Length > 200)
            throw new ArgumentException(
                "Product name cannot exceed 200 characters.",
                nameof(name));

        if (description?.Length > 5000)
            throw new ArgumentException(
                "Product description cannot exceed 5000 characters.",
                nameof(description));

        Name = normalizedName;
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change the product category
    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category ID cannot be empty.", nameof(categoryId));

        CategoryId = categoryId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Update handmade product details
    public void UpdateHandmadeDetails(
        HandmadeProductDetails? handmadeDetails)
    {
        if (Type == ProductType.Imported && handmadeDetails is not null)
        {
            throw new InvalidOperationException(
                "Imported products cannot have handmade details.");
        }

        HandmadeDetails = handmadeDetails;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change the price of a simple product
    public void ChangePrice(Money price)
    {
        EnsureSimpleProduct();
        ValidatePrice(price);

        Price = price;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Update the stock of a simple product
    public void UpdateStock(int quantity)
    {
        EnsureSimpleProduct();
        ValidateStock(quantity);

        StockQuantity = quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Add a variant to this product
    public Guid AddVariant(
        string name,
        string sku,
        Money price,
        int stockQuantity)
    {
        EnsureVariantProduct();
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (_variants.Any(v =>
            string.Equals(
                v.SKU,
                normalizedSku,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "A variant with this SKU already exists.");
        }

        var variant = new ProductVariant(
            Id,
            name,
            normalizedSku,
            price,
            stockQuantity);

        _variants.Add(variant);
        UpdatedAt = DateTimeOffset.UtcNow;

        return variant.Id;
    }

    // Update a variant name
    public void UpdateVariantName(Guid variantId, string name)
    {
        FindVariant(variantId).UpdateName(name);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Update a variant SKU
    public void UpdateVariantSKU(Guid variantId, string sku)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (_variants.Any(v =>
            v.Id != variantId &&
            string.Equals(
                v.SKU,
                normalizedSku,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "A variant with this SKU already exists.");
        }

        FindVariant(variantId).UpdateSKU(normalizedSku);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change a variant price
    public void ChangeVariantPrice(Guid variantId, Money price)
    {
        FindVariant(variantId).ChangePrice(price);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Update a variant stock
    public void UpdateVariantStock(Guid variantId, int quantity)
    {
        FindVariant(variantId).UpdateStock(quantity);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Activate a variant
    public void ActivateVariant(Guid variantId)
    {
        FindVariant(variantId).Activate();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Deactivate a variant
    public void DeactivateVariant(Guid variantId)
    {
        FindVariant(variantId).Deactivate();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Add an image to this product
    public Guid AddImage(
        string imageUrl,
        string? altText = null,
        int sortOrder = 0,
        bool isPrimary = false)
    {
        var shouldBePrimary = isPrimary || _images.Count == 0;

        var image = new ProductImage(
            Id,
            imageUrl,
            altText,
            sortOrder,
            shouldBePrimary);

        if (shouldBePrimary)
        {
            foreach (var existingImage in _images)
            {
                existingImage.RemovePrimaryDesignation();
            }
        }

        _images.Add(image);
        UpdatedAt = DateTimeOffset.UtcNow;

        return image.Id;
    }

    // Update image information
    public void UpdateImage(
        Guid imageId,
        string imageUrl,
        string? altText)
    {
        FindImage(imageId).UpdateImage(imageUrl, altText);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change image display order
    public void ChangeImageSortOrder(
        Guid imageId,
        int sortOrder)
    {
        FindImage(imageId).UpdateSortOrder(sortOrder);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Set an image as the primary product image
    public void SetPrimaryImage(Guid imageId)
    {
        var selectedImage = FindImage(imageId);

        foreach (var image in _images)
        {
            image.RemovePrimaryDesignation();
        }

        selectedImage.SetAsPrimary();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Remove an image from this product
    public void RemoveImage(Guid imageId)
    {
        var image = FindImage(imageId);

        _images.Remove(image);

        if (image.IsPrimary && _images.Count > 0)
        {
            _images
                .OrderBy(i => i.SortOrder)
                .First()
                .SetAsPrimary();
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Submit product for admin approval
    public void SubmitForApproval()
    {
        if (Status != ProductStatus.Draft &&
            Status != ProductStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only draft or rejected products can be submitted.");
        }

        if (HasVariants && !_variants.Any(v => v.IsActive))
        {
            throw new InvalidOperationException(
                "A product with variants must have at least one active variant.");
        }

        if (Type == ProductType.Handmade && HandmadeDetails is null)
        {
            throw new InvalidOperationException(
                "Handmade products must have handmade details.");
        }

        if (_images.Count == 0)
        {
            throw new InvalidOperationException(
                "A product must have at least one image.");
        }

        Status = ProductStatus.PendingApproval;
        RejectionReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(
            new ProductSubmittedForApprovalEvent(Id, StoreId));
    }

    // Approve the product
    public void Approve()
    {
        EnsureStatus(ProductStatus.PendingApproval);

        Status = ProductStatus.Published;
        RejectionReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(
            new ProductApprovedEvent(Id, StoreId));
    }

    // Reject the product
    // Reject the product
    public void Reject(string reason)
    {
        EnsureStatus(ProductStatus.PendingApproval);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        var normalizedReason = reason.Trim();

        if (normalizedReason.Length > 1000)
            throw new ArgumentException(
                "Rejection reason cannot exceed 1000 characters.",
                nameof(reason));

        Status = ProductStatus.Rejected;
        RejectionReason = normalizedReason;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(
            new ProductRejectedEvent(Id, StoreId, normalizedReason));
    }

    // Archive the product
    public void Archive()
    {
        EnsureStatus(ProductStatus.Published);

        Status = ProductStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Find a variant belonging to this product
    private ProductVariant FindVariant(Guid variantId)
    {
        if (variantId == Guid.Empty)
            throw new ArgumentException(
                "Variant ID cannot be empty.", nameof(variantId));

        return _variants.FirstOrDefault(v => v.Id == variantId)
            ?? throw new InvalidOperationException(
                "Variant was not found in this product.");
    }

    // Find an image belonging to this product
    private ProductImage FindImage(Guid imageId)
    {
        if (imageId == Guid.Empty)
            throw new ArgumentException(
                "Image ID cannot be empty.", nameof(imageId));

        return _images.FirstOrDefault(i => i.Id == imageId)
            ?? throw new InvalidOperationException(
                "Image was not found in this product.");
    }

    // Ensure this product supports variants
    private void EnsureVariantProduct()
    {
        if (!HasVariants)
            throw new InvalidOperationException(
                "This product does not support variants.");
    }

    // Ensure this product does not use variants
    private void EnsureSimpleProduct()
    {
        if (HasVariants)
            throw new InvalidOperationException(
                "Price and stock must be managed through product variants.");
    }

    // Validate the product price
    private static void ValidatePrice(Money? price)
    {
        ArgumentNullException.ThrowIfNull(price);

        if (price.Amount <= 0)
            throw new ArgumentException(
                "Product price must be greater than zero.");
    }

    // Validate the product stock
    private static void ValidateStock(int? quantity)
    {
        if (!quantity.HasValue || quantity.Value < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Stock quantity cannot be negative.");
    }

    // Validate the current product status
    private void EnsureStatus(ProductStatus expectedStatus)
    {
        if (Status != expectedStatus)
            throw new InvalidOperationException(
                $"Product must be in {expectedStatus} status.");
    }
}