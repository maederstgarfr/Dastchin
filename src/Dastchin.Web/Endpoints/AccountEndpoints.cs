
using System.Security.Claims;
using Dastchin.Application.Features.Accounts.Commands.Login;
using Dastchin.Application.Features.Accounts.Commands.Register;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dastchin.Web.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/accounts/register", RegisterAsync)
            .WithName("RegisterAccount")
            .WithTags("Accounts")
            .AllowAnonymous();

        app.MapPost("/api/accounts/login", LoginAsync)
            .WithName("LoginAccount")
            .WithTags("Accounts")
            .AllowAnonymous();

        app.MapGet("/api/accounts/me", (ClaimsPrincipal user) =>
        {
            return Results.Ok(new
            {
                userId = user.FindFirstValue(ClaimTypes.NameIdentifier),
                email = user.FindFirstValue(ClaimTypes.Email)
            });
        })
        .RequireAuthorization();
        return app;

    }

    private static async Task<IResult> RegisterAsync(
        [FromBody] RegisterCommand command,
        RegisterCommandHandler handler,
        RegisterCommandValidator validator)
    {
        var validationResult = await validator.ValidateAsync(command);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return Results.ValidationProblem(errors);
        }

        var result = await handler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return Results.BadRequest(new { error = result.Error });
        }

        return Results.Created(
            $"/api/accounts/{result.Value}",
            new { userId = result.Value });
    }

    private static async Task<IResult> LoginAsync(
        [FromBody] LoginCommand command,
        LoginCommandHandler handler,
        LoginCommandValidator validator,
        HttpContext httpContext)
    {
        var validationResult = await validator.ValidateAsync(command);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return Results.ValidationProblem(errors);
        }

        var result = await handler.HandleAsync(command);

        if (!result.IsSuccess)
            return Results.Unauthorized();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.Value.ToString()),
            new(ClaimTypes.Name, command.Email),
            new(ClaimTypes.Email, command.Email)
        };

        var identity = new ClaimsIdentity(
            claims,
            IdentityConstants.ApplicationScheme);

        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            IdentityConstants.ApplicationScheme,
            principal);

        return Results.Ok(new
        {
            userId = result.Value,
            message = "Login successful."
        });
    }
}
