using Dastchin.Domain.Entities.Stores;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IStoreRepository : IRepository<Store>
{
    Task<Store?> GetByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default);
}