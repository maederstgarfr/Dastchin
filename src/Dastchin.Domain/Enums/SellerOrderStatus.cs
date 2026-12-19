using System.ComponentModel.DataAnnotations;

namespace Dastchin.Domain.Enums;

/// <summary>
/// Defines the fulfillment status of a seller order.
/// </summary>
public enum SellerOrderStatus
{
    [Display(Name = "در انتظار پردازش")]
    Pending = 1,

    [Display(Name = "در حال آماده‌سازی")]
    Processing = 2,

    [Display(Name = "ارسال شده")]
    Shipped = 3,

    [Display(Name = "تحویل داده شده")]
    Delivered = 4,

    [Display(Name = "لغو شده")]
    Cancelled = 5,

    [Display(Name = "مرجوع شده")]
    Returned = 6
}