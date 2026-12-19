namespace Dastchin.Application.Features.Catalog.Products.Commands.DeleteProduct;

/// <summary>
/// Contains the product ID required for deletion.
/// </summary>
public sealed record DeleteProductCommand(Guid ProductId);