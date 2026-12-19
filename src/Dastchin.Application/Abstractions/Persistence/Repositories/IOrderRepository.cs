using Dastchin.Domain.Entities.Orders;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(
        string orderNumber,
        CancellationToken cancellationToken = default);
}