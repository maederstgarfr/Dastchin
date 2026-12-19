using Dastchin.Domain.Entities.Favorites;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IFavoriteRepository : IRepository<Favorite>
{
    Task<Favorite?> GetByCustomerAndProductAsync(
        Guid customerId,
        Guid productId,
        CancellationToken cancellationToken = default);
}