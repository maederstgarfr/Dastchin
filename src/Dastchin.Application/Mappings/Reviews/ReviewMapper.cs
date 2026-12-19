using Dastchin.Application.DTOs.ReviewsDto;
using Dastchin.Domain.Entities.Reviews;

namespace Dastchin.Application.Mappings.Reviews;

/// <summary>
/// Maps review domain entities to DTOs.
/// </summary>
public static class ReviewMapper
{
    // Map review summary
    public static ReviewListDto ToListDto(Review review)
    {
        ArgumentNullException.ThrowIfNull(review);

        return new ReviewListDto(
            review.Id,
            review.ProductId,
            review.CustomerId,
            review.Rating,
            review.Comment,
            review.Status,
            review.CreatedAt);
    }

    // Map complete review details
    public static ReviewDetailsDto ToDetailsDto(Review review)
    {
        ArgumentNullException.ThrowIfNull(review);

        return new ReviewDetailsDto(
            review.Id,
            review.ProductId,
            review.CustomerId,
            review.Rating,
            review.Comment,
            review.Status,
            review.RejectionReason,
            review.CreatedAt,
            review.UpdatedAt,
            review.ReviewedAt);
    }
}