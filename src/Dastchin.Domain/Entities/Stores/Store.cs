using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;
using Dastchin.Domain.Events;

namespace Dastchin.Domain.Entities.Stores;

/// <summary>
/// Represents a seller's store in the marketplace.
/// </summary>
public sealed class Store : AggregateRoot
{
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? LogoUrl { get; private set; }
    public StoreStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Store()
    {
        // Required by EF Core.
    }

    public Store(
        Guid ownerId,
        string name,
        string? description = null,
        string? logoUrl = null)
    {
        if (ownerId == Guid.Empty)
            throw new ArgumentException(
                "Owner ID cannot be empty.",
                nameof(ownerId));

        OwnerId = ownerId;
        UpdateInfo(name, description, logoUrl);

        Status = StoreStatus.PendingApproval;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateInfo(
        string name,
        string? description,
        string? logoUrl)
    {
        if (Status is StoreStatus.Closed or StoreStatus.Rejected)
            throw new InvalidOperationException(
                "Closed or rejected stores cannot be updated.");

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = NormalizeOptionalText(description);
        LogoUrl = NormalizeOptionalText(logoUrl);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Approve()
    {
        EnsureStatus(StoreStatus.PendingApproval);

        Status = StoreStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new StoreApprovedEvent(Id, OwnerId));
    }

    public void Reject()
    {
        EnsureStatus(StoreStatus.PendingApproval);

        Status = StoreStatus.Rejected;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Suspend()
    {
        EnsureStatus(StoreStatus.Active);

        Status = StoreStatus.Suspended;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reactivate()
    {
        EnsureStatus(StoreStatus.Suspended);

        Status = StoreStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Close()
    {
        if (Status is not (StoreStatus.Active or StoreStatus.Suspended))
            throw new InvalidOperationException(
                "Only active or suspended stores can be closed.");

        Status = StoreStatus.Closed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(StoreStatus expectedStatus)
    {
        if (Status != expectedStatus)
            throw new InvalidOperationException(
                $"Store must be in {expectedStatus} status.");
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}