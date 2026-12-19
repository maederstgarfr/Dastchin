using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.StoresDto;

/// <summary>
/// Represents a store in marketplace listings.
/// </summary>
public sealed record StoreListDto(
    Guid Id,
    Guid OwnerId,
    string Name,
    string? LogoUrl,
    StoreStatus Status,
    DateTimeOffset CreatedAt);