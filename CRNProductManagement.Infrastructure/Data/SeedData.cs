using CRNProductManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CRNProductManagement.Infrastructure.Identity;

public static class SeedData
{
    public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
    {
        var roleManager =
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Create Admin role
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(
                new IdentityRole("Admin"));
        }

        // Create Admin user
        var user =
            await userManager.FindByEmailAsync("admin@crn.com");

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = "admin@crn.com",
                Email = "admin@crn.com",
                EmailConfirmed = true
            };

            var result =
                await userManager.CreateAsync(
                    user,
                    "Admin@123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(
                    user,
                    "Admin");
            }
        }
    }
}