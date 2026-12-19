using Dastchin.Application.DTOs.CommonDto;
using Dastchin.Domain.ValueObjects;

namespace Dastchin.Application.Mappings.Common;

/// <summary>
/// Maps address value objects to DTOs.
/// </summary>
public static class AddressMapper
{
    // Map an address
    public static AddressDto ToDto(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);

        return new AddressDto(
            address.Province,
            address.City,
            address.Street,
            address.PostalCode,
            address.BuildingNumber,
            address.Unit);
    }
}