namespace Dastchin.Application.Features.Catalog.Products.Queries.GetProductById;

/// <summary>
/// Contains the product ID required to retrieve product details.
/// </summary>
public sealed record GetProductByIdQuery(Guid ProductId);