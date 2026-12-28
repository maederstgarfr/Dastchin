namespace Dastchin.Application.Features.Accounts.Commands.Login;

public sealed record LoginCommand(
    string Email,
    string Password);