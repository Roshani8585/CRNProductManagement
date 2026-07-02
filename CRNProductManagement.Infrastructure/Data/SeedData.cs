using CRNProductManagement.Application.Common.Constants;
using CRNProductManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CRNProductManagement.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Create Roles
        if (!await roleManager.RoleExistsAsync(RoleConstants.Admin))
        {
            await roleManager.CreateAsync(
                new IdentityRole(RoleConstants.Admin));
        }

        if (!await roleManager.RoleExistsAsync(RoleConstants.User))
        {
            await roleManager.CreateAsync(
                new IdentityRole(RoleConstants.User));
        }

        // Create Admin User
        var adminEmail = "admin@crn.com";

        var adminUser =
            await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                FullName = "System Admin",
                Email = adminEmail,
                UserName = adminEmail
            };

            var result =
                await userManager.CreateAsync(
                    adminUser,
                    "Admin@123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(
                    adminUser,
                    RoleConstants.Admin);
            }
        }
    }
}