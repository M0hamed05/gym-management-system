using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace GymManagementSystem.Web.Services;
public static class IdentitySeeder
{
    private static readonly string[] Roles =
    {
        "GymManager",
        "Receptionist",
        "Trainer",
        "Staff",
        "Member"
    };
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        "Could not create role: " +
                        string.Join(", ", result.Errors.Select(x => x.Description)));
            }
        }
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Manager seed credentials are missing from User Secrets.");
        var manager = await userManager.FindByEmailAsync(email);
        if (manager == null)
        {
            manager = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var createResult = await userManager.CreateAsync(manager, password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException(
                    "Could not create manager account: " +
                    string.Join(", ", createResult.Errors.Select(x => x.Description)));
        }
        if (!await userManager.IsInRoleAsync(manager, "GymManager"))
        {
            var roleResult = await userManager.AddToRoleAsync(manager, "GymManager");
            if (!roleResult.Succeeded)
                throw new InvalidOperationException("Could not assign GymManager role.");
        }
    }
}
