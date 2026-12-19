using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the status of a payment.
/// </summary>
public enum PaymentStatus
{
    [Display(Name = "در انتظار پرداخت")]
    Pending = 1,

    [Display(Name = "موفق")]
    Successful = 2,

    [Display(Name = "ناموفق")]
    Failed = 3,

    [Display(Name = "مسترد شده")]
    Refunded = 4
}