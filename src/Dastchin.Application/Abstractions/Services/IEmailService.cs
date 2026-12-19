namespace Dastchin.Application.Abstractions.Services;

/// <summary>
/// Defines email notification operations.
/// </summary>
public interface IEmailService
{
    Task SendAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default);
}