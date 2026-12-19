namespace Dastchin.Application.DTOs.CatalogDto;
using Dastchin.Domain.Enums;

/// <summary>
/// Represents a product item in catalog listings.
/// </summary>
public sealed record ProductListDto(
    Guid Id,
    string Name,
    ProductType Type,
    decimal? PriceFrom,
    decimal? PriceTo,
    bool HasVariants,
    bool IsAvailable,
    string? PrimaryImageUrl);

