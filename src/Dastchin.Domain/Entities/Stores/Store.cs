using Dastchin.Domain.Common;
using Dastchin.Domain.Enums;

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

    // Create a new store
    public Store(
        Guid ownerId,
        string name,
        string? description = null,
        string? logoUrl = null)
    {
        if (ownerId == Guid.Empty)
            throw new ArgumentException("Owner ID cannot be empty.", nameof(ownerId));

        OwnerId = ownerId;

        UpdateInfo(name, description, logoUrl);

        Status = StoreStatus.PendingApproval;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Update store information
    public void UpdateInfo(
        string name,
        string? description,
        string? logoUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Description = description?.Trim();
        LogoUrl = logoUrl?.Trim();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Approve the store
    public void Approve()
    {
        EnsureStatus(StoreStatus.PendingApproval);

        Status = StoreStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Reject the store
    public void Reject()
    {
        EnsureStatus(StoreStatus.PendingApproval);

        Status = StoreStatus.Rejected;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Suspend an active store
    public void Suspend()
    {
        EnsureStatus(StoreStatus.Active);

        Status = StoreStatus.Suspended;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Reactivate a suspended store
    public void Reactivate()
    {
        EnsureStatus(StoreStatus.Suspended);

        Status = StoreStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Close the store
    public void Close()
    {
        if (Status == StoreStatus.Closed)
            throw new InvalidOperationException("Store is already closed.");

        Status = StoreStatus.Closed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Validate the current store status
    private void EnsureStatus(StoreStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Store must be in {expectedStatus} status.");
        }
    }
}