using Dastchin.Application.Features.Carts.Commands.AddToCart;
using Dastchin.Application.Features.Accounts.Commands.Register;
using Microsoft.Extensions.DependencyInjection;
namespace Dastchin.Application;
using Dastchin.Application.Features.Accounts.Commands.Login;

/// <summary>
/// Registers application services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Register command handlers.
        services.AddScoped<AddToCartCommandHandler>();
        services.AddScoped<RegisterCommandHandler>();
        services.AddScoped<RegisterCommandValidator>();
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<LoginCommandValidator>();

        return services;
    }
}
