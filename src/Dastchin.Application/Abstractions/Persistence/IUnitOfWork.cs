namespace Dastchin.Application.Abstractions.Persistence;

/// <summary>
/// Defines the unit of work contract.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}