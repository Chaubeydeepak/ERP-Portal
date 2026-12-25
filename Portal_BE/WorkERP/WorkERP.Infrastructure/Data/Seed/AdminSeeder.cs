using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WorkERP.Domain.Entities;

namespace WorkERP.Infrastructure.Data.Seed
{
    // Creates the first admin when the app starts and no admin exists
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(this IServiceProvider services)
        {
            // DbContext is scoped, and at startup there is no HTTP request, so make a scope
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

            if (await db.UserRoles.AnyAsync(ur => ur.RoleId == RolePermissionSeed.AdminRoleId))
            {
                return;
            }

            var email = configuration["Seed:AdminEmail"]?.Trim().ToLowerInvariant();
            var password = configuration["Seed:AdminPassword"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                logger.LogWarning("No admin created. Set Seed:AdminEmail and Seed:AdminPassword (at least 8 characters).");
                return;
            }

            if (await db.Users.AnyAsync(u => u.Email == email))
            {
                logger.LogWarning("No admin created. A user with the email {Email} already exists.", email);
                return;
            }

            var admin = new User
            {
                FullName = "Administrator",
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };
            admin.UserRoles.Add(new UserRole { RoleId = RolePermissionSeed.AdminRoleId });

            db.Users.Add(admin);
            await db.SaveChangesAsync();
            logger.LogInformation("Admin user {Email} created.", email);
        }
    }
}
