using FluentValidation;

namespace Dastchin.Application.Features.Accounts.Commands.Login;

/// <summary>
/// Validates user login requests.
/// </summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(command => command.Password)
            .NotEmpty();
    }
}