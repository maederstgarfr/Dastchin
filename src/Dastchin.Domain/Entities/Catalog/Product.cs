using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a product listed by a store.
/// </summary>
public sealed class Product : AggregateRoot
{
    public Guid StoreId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public ProductType Type { get; private set; }

    public ProductStatus Status { get; private set; }

    public Money Price { get; private set; } = null!;

    public int StockQuantity { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsAvailable =>
        Status == ProductStatus.Published && StockQuantity > 0;

    // Create a new product
    public Product(
        Guid storeId,
        string name,
        ProductType type,
        Money price,
        int stockQuantity,
        string? description = null)
    {
        if (storeId == Guid.Empty)
            throw new ArgumentException("Store ID cannot be empty.", nameof(storeId));

        StoreId = storeId;
        Type = type;

        UpdateInfo(name, description);
        ChangePrice(price);
        UpdateStock(stockQuantity);

        Status = ProductStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Update product information
    public void UpdateInfo(string name, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = description?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change the product price
    public void ChangePrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);

        if (price.Amount <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        Price = price;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Update available stock
    public void UpdateStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        StockQuantity = quantity;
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

        Status = ProductStatus.PendingApproval;
        RejectionReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Approve the product
    public void Approve()
    {
        EnsureStatus(ProductStatus.PendingApproval);

        Status = ProductStatus.Published;
        RejectionReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Reject the product
    public void Reject(string reason)
    {
        EnsureStatus(ProductStatus.PendingApproval);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        Status = ProductStatus.Rejected;
        RejectionReason = reason.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Archive the product
    public void Archive()
    {
        if (Status != ProductStatus.Published)
        {
            throw new InvalidOperationException(
                "Only published products can be archived.");
        }

        Status = ProductStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validate the current product status
    private void EnsureStatus(ProductStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Product must be in {expectedStatus} status.");
        }
    }
}