using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Results;

namespace Dastchin.Application.Features.Accounts.Commands.Register;

/// <summary>
/// Handles user registration.
/// </summary>
public sealed class RegisterCommandHandler
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<Guid>> HandleAsync(RegisterCommand command)
    {
        return await _identityService.RegisterAsync(
            command.Email,
            command.Password);
    }
}
