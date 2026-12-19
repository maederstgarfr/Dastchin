using Dastchin.Domain.Entities.Payments;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IReadOnlyList<Payment>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}