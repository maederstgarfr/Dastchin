using Dastchin.Application.Abstractions.Persistence;
using Dastchin.Application.Abstractions.Persistence.Repositories;
using Dastchin.Infrastructure.Persistence;
using Dastchin.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Dastchin.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Dastchin.Application.Abstractions.Services;

namespace Dastchin.Infrastructure;

/// <summary>
/// Registers infrastructure services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register the application database context.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")));

        services.Configure<AdminBootstrapOptions>(
        configuration.GetSection(AdminBootstrapOptions.SectionName));

        // Register ASP.NET Core Identity.
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 1;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager();
            
        // Register repositories.
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<ISellerOrderRepository, SellerOrderRepository>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IIdentityService, IdentityService>();

        // Register the unit of work.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}