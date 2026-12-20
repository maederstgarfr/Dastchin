using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Dastchin.Domain.Entities.Carts;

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

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (IsCartUniqueConstraintViolation(exception))
        {
            // Detach failed cart entities from the change tracker.
            foreach (var entry in _context.ChangeTracker.Entries<Cart>())
            {
                entry.State = EntityState.Detached;
            }

            throw new CartAlreadyExistsException();
        }
    }

    private static bool IsCartUniqueConstraintViolation(
        DbUpdateException exception)
    {
        return exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Carts_CustomerId"
        };
    }
}