
namespace Dastchin.Application.Abstractions.Services;

/// <summary>
/// Provides information about the currently authenticated user.
/// </summary>
public interface ICurrentUserService
{
    Task<Guid?> GetUserIdAsync();
}
