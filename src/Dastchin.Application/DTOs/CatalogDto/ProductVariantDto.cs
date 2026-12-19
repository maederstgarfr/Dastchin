
namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents a product variant.
/// </summary>
public sealed record ProductVariantDto(
    Guid Id,
    string Name,
    string SKU,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    bool IsAvailable);

