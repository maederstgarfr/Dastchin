using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Commands.UpdateProduct;

/// <summary>
/// Validates product update commands.
/// </summary>
public sealed class UpdateProductCommandValidator
    : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(5000);

        RuleFor(x => x.PriceAmount)
            .GreaterThan(0)
            .When(x => x.PriceAmount.HasValue);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
            .When(x => x.StockQuantity.HasValue);

        When(x => x.HandmadeDetails is not null, () =>
        {
            RuleFor(x => x.HandmadeDetails!.MakerName)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.HandmadeDetails!.Materials)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.HandmadeDetails!.ProductionMethod)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.HandmadeDetails!.PreparationTimeDays)
                .InclusiveBetween(0, 365);

            RuleFor(x => x.HandmadeDetails!.CustomizationOptions)
                .NotEmpty()
                .MaximumLength(500)
                .When(x => x.HandmadeDetails!.IsCustomizable);

            RuleFor(x => x.HandmadeDetails!.CustomizationOptions)
                .Empty()
                .When(x => !x.HandmadeDetails!.IsCustomizable);
        });
    }
}