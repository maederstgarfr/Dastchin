using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for categories.
/// </summary>
public sealed class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public Task<Category?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            category => category.Slug == slug,
            cancellationToken);
    }
}