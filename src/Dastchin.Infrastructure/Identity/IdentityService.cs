
using Dastchin.Application.Abstractions.Services;
using Dastchin.Application.Common.Results;
using Microsoft.AspNetCore.Identity;

namespace Dastchin.Infrastructure.Identity;

/// <summary>
/// Implements identity operations using ASP.NET Core Identity.
/// </summary>
public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    
    public async Task<Result<Guid>> RegisterAsync(
        string email,
        string password)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email
        };

        var createResult = await _userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(error => error.Description));

            return Result<Guid>.Failure(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Customer");

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                roleResult.Errors.Select(error => error.Description));

            // Remove the newly created user if role assignment fails.
            await _userManager.DeleteAsync(user);

            return Result<Guid>.Failure(
                $"User registration failed while assigning the Customer role: {errors}");
        }

        return Result<Guid>.Success(user.Id);
    }


    public async Task<Result<Guid>> LoginAsync(
        string email,
        string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<Guid>.Failure(
                "Invalid email or password.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Result<Guid>.Failure(
                "Invalid email or password.");
        }

        return Result<Guid>.Success(user.Id);
    }
}
