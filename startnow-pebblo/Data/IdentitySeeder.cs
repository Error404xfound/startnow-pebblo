using Microsoft.AspNetCore.Identity;

namespace startnow_pebblo.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string adminPassword)
    {
        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();

        // STEP 1: create the roles
        string[] roles = ["Admin", "User"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));
                EnsureSuccess(result);
            }
        }

        // STEP 2: create the admin account
        const string adminEmail = "admin@localhost.com";
        const string displayName = "Albus Esguerra";

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                DisplayName =  displayName,
                UserName = adminEmail,
                Email = adminEmail,
                RegisteredDate = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                admin, adminPassword);
            EnsureSuccess(result);
        }

        // STEP 3: give the admin the Admin role
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSuccess(result);
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}