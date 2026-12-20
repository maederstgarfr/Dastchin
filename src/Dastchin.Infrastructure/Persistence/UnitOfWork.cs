using Dastchin.Application.Abstractions.Persistence;

namespace Dastchin.Infrastructure.Persistence;

/// <summary>
/// Implements the unit of work pattern using EF Core.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Persist all tracked changes in a single transaction.
    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}