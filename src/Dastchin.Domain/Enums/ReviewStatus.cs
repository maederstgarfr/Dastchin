using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the moderation status of a product review.
/// </summary>
public enum ReviewStatus
{
    [Display(Name = "در انتظار تأیید")]
    PendingApproval = 1,

    [Display(Name = "منتشر شده")]
    Published = 2,

    [Display(Name = "رد شده")]
    Rejected = 3
}