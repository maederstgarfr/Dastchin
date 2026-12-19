namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents a category in catalog listings.
/// </summary>
public sealed record CategoryListDto(
    Guid Id,
    Guid? ParentCategoryId,
    string Name,
    string Slug,
    int SortOrder,
    bool IsActive);
