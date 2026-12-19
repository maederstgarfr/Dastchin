using Dastchin.Application.DTOs.PaymentsDto;
using Dastchin.Domain.Entities.Payments;

namespace Dastchin.Application.Mappings.Payments;

/// <summary>
/// Maps payment domain entities to DTOs.
/// </summary>
public static class PaymentMapper
{
    // Map payment summary
    public static PaymentDto ToDto(Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);

        return new PaymentDto(
            payment.Id,
            payment.OrderId,
            payment.Amount.Amount,
            payment.Status,
            payment.Provider,
            payment.CreatedAt);
    }

    // Map complete payment details
    public static PaymentDetailsDto ToDetailsDto(Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);

        return new PaymentDetailsDto(
            payment.Id,
            payment.OrderId,
            payment.Amount.Amount,
            payment.Status,
            payment.Provider,
            payment.Authority,
            payment.TransactionId,
            payment.FailureReason,
            payment.CreatedAt,
            payment.CompletedAt,
            payment.RefundedAt);
    }
}