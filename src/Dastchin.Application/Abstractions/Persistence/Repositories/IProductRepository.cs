using Dastchin.Domain.Entities.Catalog;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByIdWithVariantsAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}