
using System.Security.Claims;
using Dastchin.Application.Abstractions.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace Dastchin.Web.Services;

/// <summary>
/// Provides the current user's identity information.
/// </summary>
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public CurrentUserService(
        AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<Guid?> GetUserIdAsync()
    {
        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        var userId = authenticationState.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var id)
            ? id
            : null;
    }
}
