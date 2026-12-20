using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for payments.
/// </summary>
public sealed class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Payment>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(payment => payment.OrderId == orderId)
            .ToListAsync(cancellationToken);
    }
}