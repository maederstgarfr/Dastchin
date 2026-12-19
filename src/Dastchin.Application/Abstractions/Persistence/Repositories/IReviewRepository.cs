using Dastchin.Domain.Entities.Reviews;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<Review?> GetByCustomerAndProductAsync(
        Guid customerId,
        Guid productId,
        CancellationToken cancellationToken = default);
}