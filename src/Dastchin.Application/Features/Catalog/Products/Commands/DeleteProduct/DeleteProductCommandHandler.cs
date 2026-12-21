using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Exceptions;
using Dastchin.Application.Common.Results;
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.Entities.Stores;
using Dastchin.Domain.Enums;
using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Commands.DeleteProduct;

/// <summary>
/// Handles product archival.
/// </summary>
public sealed class DeleteProductCommandHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<DeleteProductCommand> _validator;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IValidator<DeleteProductCommand> validator)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<Result<Guid>> HandleAsync(
        DeleteProductCommand command,
        CancellationToken cancellationToken = default)
    {
        // Validate the command.
        var validationResult = await _validator.ValidateAsync(
            command,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "; ",
                validationResult.Errors.Select(e => e.ErrorMessage));

            return Result<Guid>.Failure(errors);
        }

        // Ensure the user is authenticated.
        var userId = await _currentUserService.GetUserIdAsync();

        if (userId is null)
            throw new ForbiddenException("Authentication is required.");

        // Load the product.
        var product = await _productRepository.GetByIdAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
            throw new NotFoundException(
                nameof(Product),
                command.ProductId);

        // Load the product's store.
        var store = await _storeRepository.GetByIdAsync(
            product.StoreId,
            cancellationToken);

        if (store is null)
            throw new NotFoundException(
                nameof(Store),
                product.StoreId);

        // Ensure the current user owns the store.
        if (store.OwnerId != userId.Value)
            throw new ForbiddenException(
                "You do not own this product.");

        // Only active stores can manage products.
        if (store.Status != StoreStatus.Active)
            throw new ConflictException(
                "Only active stores can archive products.");

        // Archive the published product.
        if (product.Status != ProductStatus.Published)
        {
            return Result<Guid>.Failure(
                "Only published products can be archived.");
        }

        product.Archive();

        // Persist changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}