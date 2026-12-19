
using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents complete product information.
/// </summary>
public sealed record ProductDetailsDto(
    Guid Id,
    Guid StoreId,
    string Name,
    string? Description,
    Guid CategoryId,
    ProductType Type,
    ProductStatus Status,
    bool HasVariants,
    decimal? Price,
    int? StockQuantity,
    bool IsAvailable,
    string? RejectionReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<ProductVariantDto> Variants,
    IReadOnlyList<ProductImageDto> Images,
    HandmadeProductDetailsDto? HandmadeDetails);

