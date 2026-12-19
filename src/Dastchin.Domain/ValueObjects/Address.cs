namespace Dastchin.Domain.ValueObjects;

/// <summary>
/// Represents a shipping address.
/// </summary>
public sealed class Address : ValueObject
{
    public string Province { get; }
    public string City { get; }
    public string Street { get; }
    public string PostalCode { get; }
    public string? BuildingNumber { get; }
    public string? Unit { get; }

    public Address(
        string province,
        string city,
        string street,
        string postalCode,
        string? buildingNumber = null,
        string? unit = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(province);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(street);

        if (postalCode is null || postalCode.Length != 10 ||
            !postalCode.All(char.IsDigit))
        {
            throw new ArgumentException(
                "Postal code must contain exactly 10 digits.",
                nameof(postalCode));
        }

        Province = province.Trim();
        City = city.Trim();
        Street = street.Trim();
        PostalCode = postalCode;
        BuildingNumber = buildingNumber?.Trim();
        Unit = unit?.Trim();
    }

    // Return values used for equality comparison
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Province;
        yield return City;
        yield return Street;
        yield return PostalCode;
        yield return BuildingNumber;
        yield return Unit;
    }
}