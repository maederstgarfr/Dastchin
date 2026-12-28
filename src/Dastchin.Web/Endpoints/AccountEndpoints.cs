
using Dastchin.Application.Features.Accounts.Commands.Register;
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
            return Results.BadRequest(new
            {
                error = result.Error
            });
        }

        return Results.Created(
            $"/api/accounts/{result.Value}",
            new { userId = result.Value });
    }
}
