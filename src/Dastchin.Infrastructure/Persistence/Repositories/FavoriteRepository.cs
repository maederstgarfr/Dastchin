using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Favorites;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for favorites.
/// </summary>
public sealed class FavoriteRepository : Repository<Favorite>, IFavoriteRepository
{
    public FavoriteRepository(ApplicationDbContext context) : base(context) { }

    public Task<Favorite?> GetByCustomerAndProductAsync(
        Guid customerId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            favorite => favorite.CustomerId == customerId
                && favorite.ProductId == productId,
            cancellationToken);
    }
}