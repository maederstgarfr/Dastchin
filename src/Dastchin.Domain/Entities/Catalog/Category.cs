using Dastchin.Domain.Common;

namespace Dastchin.Domain.Entities.Catalog;

/// <summary>
/// Represents a product category with optional parent category.
/// </summary>
public sealed class Category : AggregateRoot
{
    private const int MaxNameLength = 100;
    private const int MaxSlugLength = 150;
    private const int MaxDescriptionLength = 500;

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
        string? description = null,
        Guid? parentCategoryId = null,
        int sortOrder = 0)
    {
        Name = NormalizeRequiredText(name, MaxNameLength, nameof(name));
        Slug = NormalizeRequiredText(slug, MaxSlugLength, nameof(slug))
            .ToLowerInvariant();

        Description = NormalizeOptionalText(
            description,
            MaxDescriptionLength,
            nameof(description));

        ValidateParentCategoryId(parentCategoryId);
        ValidateSortOrder(sortOrder);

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
        Name = NormalizeRequiredText(name, MaxNameLength, nameof(name));
        Slug = NormalizeRequiredText(slug, MaxSlugLength, nameof(slug))
            .ToLowerInvariant();

        Description = NormalizeOptionalText(
            description,
            MaxDescriptionLength,
            nameof(description));

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change the parent category
    public void ChangeParent(Guid? parentCategoryId)
    {
        ValidateParentCategoryId(parentCategoryId);

        if (parentCategoryId == Id)
        {
            throw new InvalidOperationException(
                "A category cannot be its own parent.");
        }

        ParentCategoryId = parentCategoryId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Change category display order
    public void ChangeSortOrder(int sortOrder)
    {
        ValidateSortOrder(sortOrder);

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

    // Validate required text fields
    private static string NormalizeRequiredText(
        string value,
        int maxLength,
        string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.",
                parameterName);
        }

        return normalized;
    }

    // Validate optional text fields
    private static string? NormalizeOptionalText(
        string? value,
        int maxLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.",
                parameterName);
        }

        return normalized;
    }

    // Validate the parent category identifier
    private static void ValidateParentCategoryId(Guid? parentCategoryId)
    {
        if (parentCategoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Parent category ID cannot be empty.",
                nameof(parentCategoryId));
        }
    }

    // Validate category display order
    private static void ValidateSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sortOrder),
                "Sort order cannot be negative.");
        }
    }
}