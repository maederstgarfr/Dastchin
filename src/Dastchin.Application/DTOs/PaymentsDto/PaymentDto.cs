using Dastchin.Domain.Enums;

namespace Dastchin.Application.DTOs.PaymentsDto;

/// <summary>
/// Represents a payment in the application.
/// </summary>
public sealed record PaymentDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    PaymentStatus Status,
    string Provider,
    DateTimeOffset CreatedAt);