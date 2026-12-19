using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a product category in the catalog.
/// </summary>
public sealed class Category : AggregateRoot
{
    public Guid? ParentCategoryId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    // Create a new category
    public Category(
        string name,
        string slug,
        Guid? parentCategoryId = null,
        string? description = null,
        int sortOrder = 0)
    {
        if (parentCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Parent category ID cannot be empty.",
                nameof(parentCategoryId));

        UpdateInfo(name, slug, description);

        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(
                nameof(sortOrder),
                "Sort order cannot be negative.");

        ParentCategoryId = parentCategoryId;
        SortOrder = sortOrder;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Update category information
    public void UpdateInfo(
        string name,
        string slug,
        string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        var normalizedName = name.Trim();
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        if (normalizedName.Length > 150)
            throw new ArgumentException(
                "Category name cannot exceed 150 characters.",
                nameof(name));

        if (normalizedSlug.Length > 160)
            throw new ArgumentException(
                "Category slug cannot exceed 160 characters.",
                nameof(slug));

        if (description?.Length > 1000)
            throw new ArgumentException(
                "Category description cannot exceed 1000 characters.",
                nameof(description));

        Name = normalizedName;
        Slug = normalizedSlug;

        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change the parent category
    public void ChangeParent(Guid? parentCategoryId)
    {
        if (parentCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Parent category ID cannot be empty.",
                nameof(parentCategoryId));

        if (parentCategoryId == Id)
            throw new InvalidOperationException(
                "A category cannot be its own parent.");

        ParentCategoryId = parentCategoryId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change category display order
    public void ChangeSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(
                nameof(sortOrder),
                "Sort order cannot be negative.");

        SortOrder = sortOrder;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Activate the category
    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Deactivate the category
    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}