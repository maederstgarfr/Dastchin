
namespace Dastchin.Application.Features.Carts.Commands.AddToCart;

/// <summary>
/// Defines a request to add a product to a cart.
/// </summary>
public sealed record AddToCartCommand(
    Guid ProductId,
    Guid? ProductVariantId,
    int Quantity);
