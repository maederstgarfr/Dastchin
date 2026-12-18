
namespace Dastchin.Domain.Events;

/// <summary>
/// Represents an event that occurred in the domain.
/// </summary>
public interface IDomainEvent
{
    // Record the event creation time
    DateTimeOffset OccurredOn { get; }
}
