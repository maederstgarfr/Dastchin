namespace Dastchin.Application.Common.Exceptions;

/// <summary>
/// Indicates that a customer already has a cart.
/// </summary>
public sealed class CartAlreadyExistsException : Exception
{
    public CartAlreadyExistsException()
        : base("A cart already exists for this customer.")
    {
    }
}