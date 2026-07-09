using E_Commerce.Persistence.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Persistence.Identity;

public static class AppIdentityDbContextSeed
{
    public static async Task SeedRolesAndUsersAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        // Default Roles: Admin, SuperAdmin
        string[] roles = ["Admin", "SuperAdmin"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Default Users: Mohamed -> SuperAdmin
        if (await userManager.FindByEmailAsync("mohamed@ecommerce.com") is null)
        {
            var mohamed = new ApplicationUser
            {
                UserName = "mohamed@ecommerce.com",
                Email = "mohamed@ecommerce.com",
                DisplayName = "Mohamed",
                PhoneNumber = "01000000000",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(mohamed, "Pass@w0rd");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(mohamed, "SuperAdmin");
            }
        }
    }
}
