using Dastchin.Domain.Entities.Carts;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);
}