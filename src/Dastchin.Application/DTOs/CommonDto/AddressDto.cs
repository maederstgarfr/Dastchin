namespace Dastchin.Application.DTOs.CommonDto;

/// <summary>
/// Represents a shipping or billing address.
/// </summary>
public sealed record AddressDto(
    string Province,
    string City,
    string Street,
    string PostalCode,
    string? BuildingNumber,
    string? Unit);