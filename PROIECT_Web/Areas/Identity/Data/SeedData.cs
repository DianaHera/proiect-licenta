using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using FoodWorld.Models;
using System;
using System.Threading.Tasks;

namespace FoodWorld.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Rolurile necesare aplicației
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Date pentru contul admin
            string adminEmail = "admin@example.com";
            string adminPassword = "Admin123!";

            // Verificăm dacă userul există deja
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DisplayName = "Administrator",
                    Bio = "Contul principal de administrare."
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    throw new Exception("Eroare la crearea contului admin: " +
                        string.Join(", ", result.Errors));
                }
            }
            else
            {
                // Dacă userul există deja, ne asigurăm că ARE rolul Admin
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
