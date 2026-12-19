namespace Dastchin.Application.Abstractions.Persistence;

/// <summary>
/// Defines a unit of work for persisting application changes.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}