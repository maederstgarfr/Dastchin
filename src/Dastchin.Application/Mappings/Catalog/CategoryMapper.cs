using Dastchin.Application.DTOs.CatalogDto;
using Dastchin.Domain.Entities.Catalog;

namespace Dastchin.Application.DTOs.CatalogDto;
/// <summary>
/// Maps Category domain entities to DTOs.
/// </summary>
public static class CategoryMapper
{
    // Map a category to its list DTO
    public static CategoryListDto ToListDto(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new CategoryListDto(
            category.Id,
            category.ParentCategoryId,
            category.Name,
            category.Slug,
            category.SortOrder,
            category.IsActive);
    }

    // Map a category to its details DTO
    public static CategoryDetailsDto ToDetailsDto(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new CategoryDetailsDto(
            category.Id,
            category.ParentCategoryId,
            category.Name,
            category.Slug,
            category.Description,
            category.SortOrder,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt);
    }
}