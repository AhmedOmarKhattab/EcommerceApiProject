
using Microsoft.AspNetCore.Identity;
using Session17Api.DataAccess;
using Session17Api.Models;
using System.Runtime.CompilerServices;

namespace GraduationProject.Extensions
{
    public static class UpdateDatabaseExtension
    {
        public async static Task<WebApplication>UpdateDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            await ApplyMigration.ApplyMigrationsAsync(scope);
            var context = scope.ServiceProvider.GetRequiredService<EcommerceContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await app.SeedUsersAndRoles(userManager, roleManager);
             await app.SeedAppData(context,userManager);
            return app;
        }
    }
}
