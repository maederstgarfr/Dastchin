using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for aggregate roots.
/// </summary>
public class Repository<TAggregate> : IRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<TAggregate> DbSet;

    public Repository(ApplicationDbContext context)
    {
        Context = context;
        DbSet = context.Set<TAggregate>();
    }

    // Retrieve an aggregate by its identifier.
    public async Task<TAggregate?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync(
            [id],
            cancellationToken);
    }

    // Add a new aggregate to the context.
    public async Task AddAsync(
        TAggregate aggregate,
        CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(aggregate, cancellationToken);
    }

    // Mark an aggregate for deletion.
    public void Remove(TAggregate aggregate)
    {
        DbSet.Remove(aggregate);
    }
}