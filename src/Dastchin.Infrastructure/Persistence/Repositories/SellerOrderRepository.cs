using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for seller orders.
/// </summary>
public sealed class SellerOrderRepository
    : Repository<SellerOrder>, ISellerOrderRepository
{
    public SellerOrderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<SellerOrder>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(order => order.OrderId == orderId)
            .ToListAsync(cancellationToken);
    }
}