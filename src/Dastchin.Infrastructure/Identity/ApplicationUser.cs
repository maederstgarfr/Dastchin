using Microsoft.AspNetCore.Identity;

namespace Dastchin.Infrastructure.Identity;

/// <summary>
/// Represents an application user managed by ASP.NET Core Identity.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
}