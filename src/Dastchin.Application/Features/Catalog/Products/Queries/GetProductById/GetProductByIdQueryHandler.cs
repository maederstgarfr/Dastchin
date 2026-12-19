using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Application.DTOs.CatalogDto;
using Dastchin.Application.Mappings.Catalog;
using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Queries.GetProductById;

/// <summary>
/// Handles product detail retrieval.
/// </summary>
public sealed class GetProductByIdQueryHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IValidator<GetProductByIdQuery> _validator;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        IValidator<GetProductByIdQuery> validator)
    {
        _productRepository = productRepository;
        _validator = validator;
    }

    public async Task<ProductDetailsDto?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        // Validate the query.
        await _validator.ValidateAndThrowAsync(
            query,
            cancellationToken);

        // Retrieve the product.
        var product = await _productRepository.GetByIdAsync(
            query.ProductId,
            cancellationToken);

        if (product is null)
            return null;

        // Map the product to its details DTO.
        return ProductMapper.ToDetailsDto(product);
    }
}