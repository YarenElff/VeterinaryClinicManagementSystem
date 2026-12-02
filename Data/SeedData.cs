using Microsoft.AspNetCore.Identity;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Veteriner", "Uye" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"{role} rolü oluşturulamadı.");
                    }
                }
            }

            var userManager = serviceProvider
    .GetRequiredService<UserManager<ApplicationUser>>();

var configuration = serviceProvider
    .GetRequiredService<IConfiguration>();

var adminEmail = configuration["Admin:Email"];
var adminPassword = configuration["Admin:Password"];

if (string.IsNullOrWhiteSpace(adminEmail) ||
    string.IsNullOrWhiteSpace(adminPassword))
{
    return;
}

var admin = await userManager.FindByEmailAsync(adminEmail);

if (admin != null &&
    !await userManager.IsInRoleAsync(admin, "Admin"))
{
    throw new InvalidOperationException(
        "Admin e-posta adresi başka bir kullanıcıya ait.");
}

if (admin == null)
{
    admin = new ApplicationUser
    {
        UserName = adminEmail,
        Email = adminEmail,
        FirstName = "Admin",
        LastName = "Admin"
    };

    admin.PasswordHash = userManager.PasswordHasher
        .HashPassword(admin, adminPassword);

    var result = await userManager.CreateAsync(admin);

    if (!result.Succeeded)
    {
        throw new InvalidOperationException(
            "Admin hesabı oluşturulamadı.");
    }
}

if (!await userManager.IsInRoleAsync(admin, "Admin"))
{
    var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

    if (!roleResult.Succeeded)
    {
        throw new InvalidOperationException(
            "Admin rolü atanamadı.");
    }
}
        }
    }
}