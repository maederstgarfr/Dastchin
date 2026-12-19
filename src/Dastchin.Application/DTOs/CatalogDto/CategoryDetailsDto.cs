namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents complete category information.
/// </summary>
public sealed record CategoryDetailsDto(
    Guid Id,
    Guid? ParentCategoryId,
    string Name,
    string Slug,
    string? Description,
    int SortOrder,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
