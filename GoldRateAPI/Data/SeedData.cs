using GoldRateAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace GoldRateAPI.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "BDM", "BDO", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
            }

            var adminEmail = "admin@goldrate.com";
            var existingAdmin = await userManager
                .FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Super Admin",
                    Phone = "9999999999",
                    Address = "Head Office",
                    EmployeeId = "ADM-000001",
                    EmailConfirmed = true,
                    IsActive = true,
                    LockoutEnabled = false, 
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager
                    .CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager
                        .AddToRoleAsync(admin, "Admin");
            }
        }
    }
}