using Dastchin.Domain.Enums;

namespace Dastchin.Application.Features.Catalog.Products.Commands.UpdateProduct;

/// <summary>
/// Contains the data required to update a product.
/// </summary>
public sealed record UpdateProductCommand(
    Guid ProductId,
    Guid CategoryId,
    string Name,
    string? Description,
    decimal? PriceAmount,
    int? StockQuantity,
    UpdateHandmadeDetailsInput? HandmadeDetails);

/// <summary>
/// Contains updated handmade product information.
/// </summary>
public sealed record UpdateHandmadeDetailsInput(
    string MakerName,
    string Materials,
    string ProductionMethod,
    int PreparationTimeDays,
    bool IsCustomizable,
    string? CustomizationOptions,
    bool IsMadeToOrder);