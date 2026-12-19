namespace Dastchin.Application.Abstractions.Services;

/// <summary>
/// Defines order number generation.
/// </summary>
public interface IOrderNumberGenerator
{
    Task<string> GenerateAsync(
        CancellationToken cancellationToken = default);
}