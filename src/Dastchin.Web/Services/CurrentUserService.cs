using System.Security.Claims;
using Dastchin.Application.Abstractions.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

namespace Dastchin.Web.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _httpContextAccessor = httpContextAccessor;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<Guid?> GetUserIdAsync()
    {
        var httpUser = _httpContextAccessor.HttpContext?.User;

        if (httpUser?.Identity?.IsAuthenticated == true)
        {
            return GetUserId(httpUser);
        }

        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        return GetUserId(authenticationState.User);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var id)
            ? id
            : null;
    }
}