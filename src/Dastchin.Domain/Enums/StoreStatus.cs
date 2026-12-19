using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the lifecycle status of a store.
/// </summary>
public enum StoreStatus
{
    [Display(Name = "در انتظار تأیید")]
    PendingApproval = 1,

    [Display(Name = "فعال")]
    Active = 2,

    [Display(Name = "تعلیق شده")]
    Suspended = 3,

    [Display(Name = "رد شده")]
    Rejected = 4,

    [Display(Name = "بسته شده")]
    Closed = 5
}