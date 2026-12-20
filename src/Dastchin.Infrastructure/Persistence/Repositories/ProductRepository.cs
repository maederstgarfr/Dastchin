using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Dastchin.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implements persistence operations for products.
/// </summary>
public sealed class ProductRepository
    : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Product?> GetByIdWithVariantsAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Product>()
            .Include(product => product.Variants)
            .FirstOrDefaultAsync(
                product => product.Id == productId,
                cancellationToken);
    }
}