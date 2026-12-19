using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Commands.DeleteProduct;

/// <summary>
/// Validates product deletion commands.
/// </summary>
public sealed class DeleteProductCommandValidator
    : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();
    }
}