using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for orders.
/// </summary>
public sealed class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    public Task<Order?> GetByOrderNumberAsync(
        string orderNumber,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            order => order.OrderNumber == orderNumber,
            cancellationToken);
    }
}