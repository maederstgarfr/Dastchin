using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Domain.Entities.Catalog;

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
}