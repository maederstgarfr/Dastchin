namespace Dastchin.Application.DTOs.FavoritesDto;

/// <summary>
/// Represents a favorite product.
/// </summary>
public sealed record FavoriteDto(
    Guid Id,
    Guid CustomerId,
    Guid ProductId,
    DateTimeOffset CreatedAt);