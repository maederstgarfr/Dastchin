using Dastchin.Application.DTOs.FavoritesDto;
using Dastchin.Domain.Entities.Favorites;

namespace Dastchin.Application.Mappings.Favorites;

/// <summary>
/// Maps Favorite domain entities to DTOs.
/// </summary>
public static class FavoriteMapper
{
    // Map a favorite to its DTO
    public static FavoriteDto ToDto(Favorite favorite)
    {
        ArgumentNullException.ThrowIfNull(favorite);

        return new FavoriteDto(
            favorite.Id,
            favorite.CustomerId,
            favorite.ProductId,
            favorite.CreatedAt);
    }
}