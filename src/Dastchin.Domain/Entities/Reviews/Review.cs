using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;

namespace Dastchin.Domain.Entities.Reviews;

/// <summary>
/// Represents a customer's review of a product.
/// </summary>
public sealed class Review : AggregateRoot
{
    public Guid ProductId { get; private set; }

    public Guid CustomerId { get; private set; }

    public int Rating { get; private set; }

    public string? Comment { get; private set; }

    public ReviewStatus Status { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    // Create a new product review
    public Review(Guid productId, Guid customerId, int rating, string? comment)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));

        ValidateRating(rating);
        ValidateComment(comment);

        ProductId = productId;
        CustomerId = customerId;
        Rating = rating;
        Comment = NormalizeComment(comment);

        Status = ReviewStatus.PendingApproval;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Update review content and request moderation again
    public void UpdateContent(int rating, string? comment)
    {
        ValidateRating(rating);
        ValidateComment(comment);

        Rating = rating;
        Comment = NormalizeComment(comment);

        Status = ReviewStatus.PendingApproval;
        RejectionReason = null;
        ReviewedAt = null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Approve the review
    public void Approve()
    {
        EnsurePendingApproval();

        Status = ReviewStatus.Published;
        RejectionReason = null;
        ReviewedAt = DateTimeOffset.UtcNow;
    }

    // Reject the review
    public void Reject(string reason)
    {
        EnsurePendingApproval();
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        Status = ReviewStatus.Rejected;
        RejectionReason = reason.Trim();
        ReviewedAt = DateTimeOffset.UtcNow;
    }

    // Ensure the review is awaiting moderation
    private void EnsurePendingApproval()
    {
        if (Status != ReviewStatus.PendingApproval)
        {
            throw new InvalidOperationException(
                "Only pending reviews can be moderated.");
        }
    }

    // Validate the rating range
    private static void ValidateRating(int rating)
    {
        if (rating < 1 || rating > 5)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rating),
                "Rating must be between 1 and 5.");
        }
    }

    // Validate the comment length
    private static void ValidateComment(string? comment)
    {
        if (comment?.Length > 2000)
        {
            throw new ArgumentException(
                "Review comment cannot exceed 2000 characters.",
                nameof(comment));
        }
    }

    // Normalize optional review text
    private static string? NormalizeComment(string? comment)
    {
        return string.IsNullOrWhiteSpace(comment)
            ? null
            : comment.Trim();
    }
}