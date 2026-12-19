using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Queries.GetProductById;

/// <summary>
/// Validates product detail queries.
/// </summary>
public sealed class GetProductByIdQueryValidator
    : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();
    }
}