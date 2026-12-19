
namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents a product image.
/// </summary>
public sealed record ProductImageDto(
    Guid Id,
    string ImageUrl,
    string? AltText,
    int SortOrder,
    bool IsPrimary);

