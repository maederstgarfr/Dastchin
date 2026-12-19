using Dastchin.Domain.Enums;
using FluentValidation;

namespace Dastchin.Application.Features.Catalog.Products.Commands.CreateProduct;

/// <summary>
/// Validates product creation commands.
/// </summary>
public sealed class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.StoreId)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(5000);

        RuleFor(x => x.Type)
            .IsInEnum();

        // Validate simple product pricing and stock.
        When(x => !x.HasVariants, () =>
        {
            RuleFor(x => x.PriceAmount)
                .NotNull()
                .GreaterThan(0);

            RuleFor(x => x.StockQuantity)
                .NotNull()
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Variants)
                .Must(v => v.Count == 0)
                .WithMessage(
                    "Simple products cannot contain variants.");
        });

        // Variant products cannot have base pricing or stock.
        When(x => x.HasVariants, () =>
        {
            RuleFor(x => x.PriceAmount)
                .Null();

            RuleFor(x => x.StockQuantity)
                .Null();

            RuleForEach(x => x.Variants)
                .ChildRules(variant =>
                {
                    variant.RuleFor(v => v.Name)
                        .NotEmpty()
                        .MaximumLength(150);

                    variant.RuleFor(v => v.SKU)
                        .NotEmpty()
                        .MaximumLength(64);

                    variant.RuleFor(v => v.PriceAmount)
                        .GreaterThan(0);

                    variant.RuleFor(v => v.StockQuantity)
                        .GreaterThanOrEqualTo(0);
                });
        });

        // Validate handmade product information when provided.
        RuleFor(x => x.HandmadeDetails)
            .Null()
            .When(x => x.Type == ProductType.Imported);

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
                .When(x =>
                    x.HandmadeDetails!.IsCustomizable);

            RuleFor(x => x.HandmadeDetails!.CustomizationOptions)
                .Empty()
                .When(x =>
                    !x.HandmadeDetails!.IsCustomizable);
        });

        // Validate product images.
        RuleForEach(x => x.Images)
            .ChildRules(image =>
            {
                image.RuleFor(i => i.ImageUrl)
                    .NotEmpty()
                    .MaximumLength(2048);

                image.RuleFor(i => i.AltText)
                    .MaximumLength(300);

                image.RuleFor(i => i.SortOrder)
                    .GreaterThanOrEqualTo(0);
            });
    }
}