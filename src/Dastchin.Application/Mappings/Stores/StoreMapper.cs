using Dastchin.Application.DTOs.StoresDto;
using Dastchin.Domain.Entities.Stores;

namespace Dastchin.Application.Mappings.Stores;

/// <summary>
/// Maps Store domain entities to DTOs.
/// </summary>
public static class StoreMapper
{
    // Map a store to its list DTO
    public static StoreListDto ToListDto(Store store)
    {
        ArgumentNullException.ThrowIfNull(store);

        return new StoreListDto(
            store.Id,
            store.OwnerId,
            store.Name,
            store.LogoUrl,
            store.Status,
            store.CreatedAt);
    }

    // Map a store to its details DTO
    public static StoreDetailsDto ToDetailsDto(Store store)
    {
        ArgumentNullException.ThrowIfNull(store);

        return new StoreDetailsDto(
            store.Id,
            store.OwnerId,
            store.Name,
            store.Description,
            store.LogoUrl,
            store.Status,
            store.CreatedAt,
            store.UpdatedAt);
    }
}