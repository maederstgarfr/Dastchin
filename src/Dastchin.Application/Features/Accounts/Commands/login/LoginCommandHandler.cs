using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Results;

namespace Dastchin.Application.Features.Accounts.Commands.Login;

/// <summary>
/// Handles user login requests.
/// </summary>
public sealed class LoginCommandHandler
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<Guid>> HandleAsync(LoginCommand command)
    {
        return await _identityService.LoginAsync(
            command.Email,
            command.Password);
    }
}