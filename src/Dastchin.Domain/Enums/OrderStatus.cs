using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the lifecycle status of a customer order.
/// </summary>
public enum OrderStatus
{
    [Display(Name = "در انتظار پرداخت")]
    PendingPayment = 1,

    [Display(Name = "پرداخت شده")]
    Paid = 2,

    [Display(Name = "بخشی از سفارش تکمیل شده")]
    PartiallyFulfilled = 3,

    [Display(Name = "تکمیل شده")]
    Completed = 4,

    [Display(Name = "لغو شده")]
    Cancelled = 5,

    [Display(Name = "مسترد شده")]
    Refunded = 6
}