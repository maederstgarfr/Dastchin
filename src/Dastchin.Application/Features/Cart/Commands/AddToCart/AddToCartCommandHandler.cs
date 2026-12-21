
using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Exceptions;
using Dastchin.Application.Common.Results;
using Dastchin.Domain.Entities.Carts;
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.Enums;

namespace Dastchin.Application.Features.Carts.Commands.AddToCart;

/// <summary>
/// Handles adding products to a customer's cart.
/// </summary>
public sealed class AddToCartCommandHandler
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public AddToCartCommandHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> HandleAsync(
        AddToCartCommand command,
        CancellationToken cancellationToken = default)
    {
        // Validate the requested quantity.
        if (command.Quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(command.Quantity),
                "Quantity must be greater than zero.");

        // Ensure the user is authenticated.
        var userId = await _currentUserService.GetUserIdAsync();

        if (userId is null)
            throw new ForbiddenException(
                "Authentication is required.");

        // Load the product and its variants.
        var product = await _productRepository.GetByIdWithVariantsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
            throw new NotFoundException(
                nameof(Product),
                command.ProductId);

        // Only published products can be added to a cart.
        if (product.Status != ProductStatus.Published)
            throw new ConflictException(
                "Only published products can be added to a cart.");

        if (!product.IsAvailable)
            throw new ConflictException(
                "This product is currently unavailable.");

        int availableStock;

        if (product.HasVariants)
        {
            // A variant is required for products with variants.
            if (command.ProductVariantId is null)
                throw new ConflictException(
                    "A product variant must be selected.");

            var variant = product.Variants.FirstOrDefault(
                item => item.Id == command.ProductVariantId.Value);

            if (variant is null)
                throw new NotFoundException(
                    nameof(ProductVariant),
                    command.ProductVariantId.Value);

            if (!variant.IsAvailable)
                throw new ConflictException(
                    "This product variant is unavailable.");

            availableStock = variant.StockQuantity;
        }
        else
        {
            // Simple products cannot receive a variant ID.
            if (command.ProductVariantId.HasValue)
                throw new ConflictException(
                    "This product does not support variants.");

            availableStock = product.StockQuantity!.Value;
        }

        // Load the customer's cart.
        var cart = await _cartRepository.GetByCustomerIdAsync(
            userId.Value,
            cancellationToken);

        if (cart is null)
        {
            // Create a cart if the customer does not have one.
            cart = new Cart(userId.Value);

            await _cartRepository.AddAsync(
                cart,
                cancellationToken);

            // Validate stock and add the item before saving.
            AddItemWithStockValidation(
                cart,
                product,
                command,
                availableStock);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (CartAlreadyExistsException)
            {
                // Another request created the customer's cart first.
                cart = await _cartRepository.GetByCustomerIdAsync(
                    userId.Value,
                    cancellationToken)
                    ?? throw new InvalidOperationException(
                        "The customer's cart could not be retrieved.");

                // Add the item to the existing cart.
                AddItemWithStockValidation(
                    cart,
                    product,
                    command,
                    availableStock);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return Result<Guid>.Success(cart.Id);
        }

        // Add the item to the existing cart.
        AddItemWithStockValidation(
            cart,
            product,
            command,
            availableStock);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(cart.Id);
    }

    private static void AddItemWithStockValidation(
        Cart cart,
        Product product,
        AddToCartCommand command,
        int availableStock)
    {
        // Calculate the total requested quantity.
        var existingItem = cart.Items.FirstOrDefault(
            item =>
                item.ProductId == product.Id &&
                item.ProductVariantId == command.ProductVariantId);

        var totalQuantity = checked(
            (existingItem?.Quantity ?? 0) + command.Quantity);

        if (totalQuantity > availableStock)
            throw new ConflictException(
                $"Only {availableStock} units are available.");

        cart.AddItem(
            product.Id,
            command.ProductVariantId,
            command.Quantity);
    }
}
