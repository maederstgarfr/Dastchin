using Dastchin.Application.Abstractions.Services;
using System.Security.Claims;
using Dastchin.Application.Features.Accounts.Commands.Login;
using Dastchin.Application.Features.Accounts.Commands.Register;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Dastchin.Infrastructure.Identity;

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

        app.MapPost("/api/accounts/logout", (Delegate)LogoutAsync)
            .WithName("LogoutAccount")
            .WithTags("Accounts")
            .RequireAuthorization();

        app.MapGet("/api/accounts/me", async (ICurrentUserService currentUserService) =>
        {
            var userId = await currentUserService.GetUserIdAsync();

            if (userId is null)
                return Results.Unauthorized();

            return Results.Ok(new
            {
                userId
            });
        })
        .WithName("GetCurrentAccount")
        .WithTags("Accounts")
        .RequireAuthorization();

        app.MapGet("/api/accounts/admin-test", () =>
        {
            return Results.Ok(new
            {
                message = "Admin authorization successful."
            });
        })
        .WithName("AdminAuthorizationTest")
        .WithTags("Accounts")
        .RequireAuthorization(policy => policy.RequireRole("Admin"));
        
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
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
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

        var user = await userManager.FindByIdAsync(
            result.Value.ToString());

        if (user is null)
            return Results.Unauthorized();

        await signInManager.SignInAsync(
            user,
            isPersistent: false);

        return Results.Ok(new
        {
            userId = result.Value,
            message = "Login successful."
        });
    }


    private static async Task<IResult> LogoutAsync(
        HttpContext httpContext)
    {
        await httpContext.SignOutAsync(
            IdentityConstants.ApplicationScheme);

        return Results.NoContent();
    }
}
