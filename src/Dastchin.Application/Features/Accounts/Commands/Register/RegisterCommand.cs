namespace Dastchin.Application.Features.Accounts.Commands.Register;

/// <summary>
/// Contains the data required to register a new user.
/// </summary>
public sealed record RegisterCommand(
    string Email,
    string Password);
