using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the lifecycle status of a product.
/// </summary>
public enum ProductStatus
{
    [Display(Name = "پیش‌نویس")]
    Draft = 1,

    [Display(Name = "در انتظار تأیید")]
    PendingApproval = 2,

    [Display(Name = "منتشر شده")]
    Published = 3,

    [Display(Name = "رد شده")]
    Rejected = 4,

    [Display(Name = "بایگانی شده")]
    Archived = 5
}

