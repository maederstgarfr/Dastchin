using Dastchin.Domain.Common;

namespace Dastchin.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for aggregate roots.
/// </summary>
public interface IRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    Task<TAggregate?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TAggregate aggregate,
        CancellationToken cancellationToken = default);

    void Remove(TAggregate aggregate);
}