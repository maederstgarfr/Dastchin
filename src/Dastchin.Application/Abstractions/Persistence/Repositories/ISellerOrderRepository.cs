using Dastchin.Domain.Entities.Orders;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface ISellerOrderRepository : IRepository<SellerOrder>
{
    Task<IReadOnlyList<SellerOrder>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}