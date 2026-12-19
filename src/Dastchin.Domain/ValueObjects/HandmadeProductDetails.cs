namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Represents additional information for handmade products.
/// </summary>
public sealed class HandmadeProductDetails : ValueObject
{
    private const int MaxTextLength = 500;

    public string MakerName { get; }

    public string Materials { get; }

    public string ProductionMethod { get; }

    public int PreparationTimeDays { get; }

    public bool IsCustomizable { get; }

    public string? CustomizationOptions { get; }

    public bool IsMadeToOrder { get; }

    // Create handmade product details
    public HandmadeProductDetails(
        string makerName,
        string materials,
        string productionMethod,
        int preparationTimeDays,
        bool isCustomizable,
        string? customizationOptions,
        bool isMadeToOrder)
    {
        MakerName = NormalizeRequiredText(
            makerName,
            nameof(makerName));

        Materials = NormalizeRequiredText(
            materials,
            nameof(materials));

        ProductionMethod = NormalizeRequiredText(
            productionMethod,
            nameof(productionMethod));

        if (preparationTimeDays < 0 || preparationTimeDays > 365)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preparationTimeDays),
                "Preparation time must be between 0 and 365 days.");
        }

        var normalizedOptions = NormalizeOptionalText(
            customizationOptions,
            nameof(customizationOptions));

        if (isCustomizable && normalizedOptions is null)
        {
            throw new ArgumentException(
                "Customization options are required for customizable products.",
                nameof(customizationOptions));
        }

        if (!isCustomizable && normalizedOptions is not null)
        {
            throw new ArgumentException(
                "Customization options require the product to be customizable.",
                nameof(customizationOptions));
        }

        PreparationTimeDays = preparationTimeDays;
        IsCustomizable = isCustomizable;
        CustomizationOptions = normalizedOptions;
        IsMadeToOrder = isMadeToOrder;
    }

    // Validate and normalize required text
    private static string NormalizeRequiredText(
        string value,
        string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        var normalized = value.Trim();

        if (normalized.Length > MaxTextLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {MaxTextLength} characters.",
                parameterName);
        }

        return normalized;
    }

    // Validate and normalize optional text
    private static string? NormalizeOptionalText(
        string? value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();

        if (normalized.Length > MaxTextLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {MaxTextLength} characters.",
                parameterName);
        }

        return normalized;
    }

    // Compare handmade details by value
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MakerName;
        yield return Materials;
        yield return ProductionMethod;
        yield return PreparationTimeDays;
        yield return IsCustomizable;
        yield return CustomizationOptions;
        yield return IsMadeToOrder;
    }
}