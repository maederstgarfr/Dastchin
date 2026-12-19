using Dastchin.Domain.Enums;

namespace Dastchin.Application.Features.Catalog.Products.Commands.CreateProduct;

/// <summary>
/// Contains the data required to create a product.
/// </summary>
public sealed record CreateProductCommand(
    Guid StoreId,
    Guid CategoryId,
    string Name,
    string? Description,
    ProductType Type,
    bool HasVariants,
    decimal? PriceAmount,
    int? StockQuantity,
    CreateHandmadeDetailsInput? HandmadeDetails,
    IReadOnlyList<CreateProductVariantInput> Variants,
    IReadOnlyList<CreateProductImageInput> Images);

/// <summary>
/// Contains initial variant information.
/// </summary>
public sealed record CreateProductVariantInput(
    string Name,
    string SKU,
    decimal PriceAmount,
    int StockQuantity);

/// <summary>
/// Contains initial product image information.
/// </summary>
public sealed record CreateProductImageInput(
    string ImageUrl,
    string? AltText,
    int SortOrder,
    bool IsPrimary);

/// <summary>
/// Contains handmade product information.
/// </summary>
public sealed record CreateHandmadeDetailsInput(
    string MakerName,
    string Materials,
    string ProductionMethod,
    int PreparationTimeDays,
    bool IsCustomizable,
    string? CustomizationOptions,
    bool IsMadeToOrder);