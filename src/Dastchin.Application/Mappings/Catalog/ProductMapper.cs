
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.ValueObjects;
using Dastchin.Application.DTOs.CatalogDto;

namespace Dastchin.Application.Mappings.Catalog;

/// <summary>
/// Maps Product domain entities to catalog DTOs.
/// </summary>
public static class ProductMapper
{
    // Map a product to a catalog list item
    public static ProductListDto ToListDto(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        decimal? priceFrom;
        decimal? priceTo;

        if (product.HasVariants)
        {
            var activePrices = product.Variants
                .Where(v => v.IsActive)
                .Select(v => v.Price.Amount)
                .ToArray();

            priceFrom = activePrices.Length > 0
                ? activePrices.Min()
                : null;

            priceTo = activePrices.Length > 0
                ? activePrices.Max()
                : null;
        }
        else
        {
            priceFrom = product.Price?.Amount;
            priceTo = product.Price?.Amount;
        }

        var primaryImage = product.Images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .FirstOrDefault();

        return new ProductListDto(
            product.Id,
            product.Name,
            product.Type,
            priceFrom,
            priceTo,
            product.HasVariants,
            product.IsAvailable,
            primaryImage?.ImageUrl);
    }

    // Map a product to its complete details
    public static ProductDetailsDto ToDetailsDto(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDetailsDto(
            product.Id,
            product.StoreId,
            product.Name,
            product.Description,
            product.CategoryId,
            product.Type,
            product.Status,
            product.HasVariants,
            product.Price?.Amount,
            product.StockQuantity,
            product.IsAvailable,
            product.RejectionReason,
            product.CreatedAt,
            product.UpdatedAt,
            product.Variants
                .Select(ToVariantDto)
                .ToArray(),
            product.Images
                .OrderBy(i => i.SortOrder)
                .Select(ToImageDto)
                .ToArray(),
            product.HandmadeDetails is null
                ? null
                : ToHandmadeDetailsDto(product.HandmadeDetails));
    }

    // Map a product variant
    private static ProductVariantDto ToVariantDto(
        ProductVariant variant)
    {
        return new ProductVariantDto(
            variant.Id,
            variant.Name,
            variant.SKU,
            variant.Price.Amount,
            variant.StockQuantity,
            variant.IsActive,
            variant.IsAvailable);
    }

    // Map a product image
    private static ProductImageDto ToImageDto(
        ProductImage image)
    {
        return new ProductImageDto(
            image.Id,
            image.ImageUrl,
            image.AltText,
            image.SortOrder,
            image.IsPrimary);
    }

    // Map handmade product information
    private static HandmadeProductDetailsDto ToHandmadeDetailsDto(
        HandmadeProductDetails details)
    {
        return new HandmadeProductDetailsDto(
            details.MakerName,
            details.Materials,
            details.ProductionMethod,
            details.PreparationTimeDays,
            details.IsCustomizable,
            details.CustomizationOptions,
            details.IsMadeToOrder);
    }
}
