
namespace Dastchin.Application.DTOs.CatalogDto;

/// <summary>
/// Represents handmade product information.
/// </summary>
public sealed record HandmadeProductDetailsDto(
    string MakerName,
    string Materials,
    string ProductionMethod,
    int PreparationTimeDays,
    bool IsCustomizable,
    string? CustomizationOptions,
    bool IsMadeToOrder);

