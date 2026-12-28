using Microsoft.AspNetCore.Identity;

namespace Dastchin.Infrastructure.Identity;

public static class RoleSeeder
{
    private static readonly string[] Roles =
    [
        "Customer",
        "Seller",
        "Admin"
    ];

    public static async Task SeedAsync(
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var roleName in Roles)
        {
            var roleExists = await roleManager.RoleExistsAsync(roleName);

            if (roleExists)
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole<Guid>(roleName));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {errors}");
            }
        }
    }
}