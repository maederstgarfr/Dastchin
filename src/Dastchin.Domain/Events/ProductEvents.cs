namespace Dastchin.Domain.Events;

/// <summary>
/// Represents product-related domain events.
/// </summary>
public sealed record ProductSubmittedForApprovalEvent(
    Guid ProductId,
    Guid StoreId) : DomainEvent;

/// <summary>
/// Represents an approved product.
/// </summary>
public sealed record ProductApprovedEvent(
    Guid ProductId,
    Guid StoreId) : DomainEvent;

/// <summary>
/// Represents a rejected product.
/// </summary>
public sealed record ProductRejectedEvent(
    Guid ProductId,
    Guid StoreId,
    string Reason) : DomainEvent;