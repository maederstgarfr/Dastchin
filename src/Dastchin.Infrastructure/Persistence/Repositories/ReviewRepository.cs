using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for reviews.
/// </summary>
public sealed class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context) { }

    public Task<Review?> GetByCustomerAndProductAsync(
        Guid customerId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            review => review.CustomerId == customerId
                && review.ProductId == productId,
            cancellationToken);
    }
}