using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.PaymentsDto;

/// <summary>
/// Represents complete payment information.
/// </summary>
public sealed record PaymentDetailsDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    PaymentStatus Status,
    string Provider,
    string? Authority,
    string? TransactionId,
    string? FailureReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? RefundedAt);