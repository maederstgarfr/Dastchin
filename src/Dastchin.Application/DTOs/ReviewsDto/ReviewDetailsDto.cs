using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.ReviewsDto;

/// <summary>
/// Represents complete review information.
/// </summary>
public sealed record ReviewDetailsDto(
    Guid Id,
    Guid ProductId,
    Guid CustomerId,
    int Rating,
    string? Comment,
    ReviewStatus Status,
    string? RejectionReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? ReviewedAt);