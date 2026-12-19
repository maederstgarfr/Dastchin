using Dastchin.Domain.Enums;


namespace Dastchin.Application.DTOs.StoresDto;

/// <summary>
/// Represents complete store information.
/// </summary>
public sealed record StoreDetailsDto(
    Guid Id,
    Guid OwnerId,
    string Name,
    string? Description,
    string? LogoUrl,
    StoreStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);