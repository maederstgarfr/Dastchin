using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Exceptions;
using Dastchin.Application.Common.Results;
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.Enums;
using Dastchin.Domain.ValueObjects;
using Dastchin.Domain.Entities.Stores;

namespace Dastchin.Application.Features.Catalog.Products.Commands.CreateProduct;

/// <summary>
/// Handles product creation.
/// </summary>
public sealed class CreateProductCommandHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        // Ensure the user is authenticated.
        var userId = await _currentUserService.GetUserIdAsync();

        if (userId is null)
            throw new ForbiddenException("Authentication is required.");

        // Load the store.
        var store = await _storeRepository.GetByIdAsync(
            command.StoreId,
            cancellationToken);

        if (store is null)
            throw new NotFoundException(
                nameof(Store),
                command.StoreId);

        // Ensure the current user owns the store.
        if (store.OwnerId != userId.Value)
            throw new ForbiddenException(
                "You do not own this store.");

        // Only active stores can create products.
        if (store.Status != StoreStatus.Active)
            throw new ConflictException(
                "Only active stores can create products.");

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

        // Create the product aggregate.
        var product = new Product(
            store.Id,
            command.Name,
            command.Type,
            command.CategoryId,
            command.HasVariants,
            command.PriceAmount.HasValue
                ? new Money(command.PriceAmount.Value)
                : null,
            command.StockQuantity,
            command.Description,
            handmadeDetails);

        // Add initial variants.
        foreach (var variant in command.Variants)
        {
            product.AddVariant(
                variant.Name,
                variant.SKU,
                new Money(variant.PriceAmount),
                variant.StockQuantity);
        }

        // Add initial images.
        foreach (var image in command.Images)
        {
            product.AddImage(
                image.ImageUrl,
                image.AltText,
                image.SortOrder,
                image.IsPrimary);
        }

        // Persist the product.
        await _productRepository.AddAsync(
            product,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}