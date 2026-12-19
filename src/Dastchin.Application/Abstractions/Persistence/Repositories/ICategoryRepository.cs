using Dastchin.Domain.Entities.Catalog;

namespace Dastchin.Application.Abstractions.Persistence.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}