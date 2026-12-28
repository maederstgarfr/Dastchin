
using Dastchin.Application.Common.Results;

namespace Dastchin.Application.Abstractions.Services;

/// <summary>
/// Manages application identity operations.
/// </summary>
public interface IIdentityService
{
    Task<Result<Guid>> RegisterAsync(
        string email,
        string password);

    Task<Result<Guid>> LoginAsync(
        string email,
        string password);
}
