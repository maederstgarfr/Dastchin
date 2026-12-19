using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.ReviewsDto;

/// <summary>
/// Represents a review in a product review list.
/// </summary>
public sealed record ReviewListDto(
    Guid Id,
    Guid ProductId,
    Guid CustomerId,
    int Rating,
    string? Comment,
    ReviewStatus Status,
    DateTimeOffset CreatedAt);