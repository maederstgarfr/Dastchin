using Dastchin.Application.Features.Carts.Commands.AddToCart;
using Microsoft.Extensions.DependencyInjection;

namespace Dastchin.Application;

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

        return services;
    }
}