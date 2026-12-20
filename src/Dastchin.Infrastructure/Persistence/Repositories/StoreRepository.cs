using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for stores.
/// </summary>
public sealed class StoreRepository : Repository<Store>, IStoreRepository
{
    public StoreRepository(ApplicationDbContext context) : base(context) { }

    public Task<Store?> GetByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            store => store.OwnerId == ownerId,
            cancellationToken);
    }
}