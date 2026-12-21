using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Exceptions;
using Dastchin.Application.Common.Results;
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.Entities.Stores;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;
using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Commands.UpdateProduct;

/// <summary>
/// Handles product update operations.
/// </summary>
public sealed class UpdateProductCommandHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateProductCommand> _validator;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateProductCommand> validator)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<Result<Guid>> HandleAsync(
        UpdateProductCommand command,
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

        // Only active stores can update products.
        if (store.Status != StoreStatus.Active)
            throw new ConflictException(
                "Only active stores can update products.");

        // Only draft and rejected products can be edited.
        if (product.Status != ProductStatus.Draft &&
            product.Status != ProductStatus.Rejected)
        {
            throw new ConflictException(
                "Only draft or rejected products can be updated.");
        }

        // Ensure the category exists and is active.
        var category = await _categoryRepository.GetByIdAsync(
            command.CategoryId,
            cancellationToken);

        if (category is null)
            throw new NotFoundException(
                nameof(Category),
                command.CategoryId);

        if (!category.IsActive)
            throw new ConflictException(
                "Products cannot be assigned to inactive categories.");

        // Validate pricing and stock according to product type.
        if (product.HasVariants)
        {
            if (command.PriceAmount.HasValue ||
                command.StockQuantity.HasValue)
            {
                return Result<Guid>.Failure(
                    "Products with variants cannot have a base price or stock.");
            }
        }
        else
        {
            if (!command.PriceAmount.HasValue ||
                !command.StockQuantity.HasValue)
            {
                return Result<Guid>.Failure(
                    "Simple products require both price and stock quantity.");
            }
        }

        // Create handmade details when provided.
        var handmadeDetails = command.HandmadeDetails is null
            ? null
            : new HandmadeProductDetails(
                command.HandmadeDetails.MakerName,
                command.HandmadeDetails.Materials,
                command.HandmadeDetails.ProductionMethod,
                command.HandmadeDetails.PreparationTimeDays,
                command.HandmadeDetails.IsCustomizable,
                command.HandmadeDetails.CustomizationOptions,
                command.HandmadeDetails.IsMadeToOrder);

        // Update the product aggregate.
        product.UpdateInfo(
            command.Name,
            command.Description);

        product.ChangeCategory(command.CategoryId);

        product.UpdateHandmadeDetails(handmadeDetails);

        // Update base price and stock for simple products.
        if (!product.HasVariants)
        {
            product.ChangePrice(
                new Money(command.PriceAmount!.Value));

            product.UpdateStock(
                command.StockQuantity!.Value);
        }

        // Persist changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}