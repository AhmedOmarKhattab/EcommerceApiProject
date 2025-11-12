
using Microsoft.AspNetCore.Identity;
using Session17Api.Models;
using System.Runtime.CompilerServices;

namespace GraduationProject.Extensions
{
    public static class AppUsersAndRolesSeeding
    {
        public static async Task<WebApplication> SeedUsersAndRoles(this WebApplication application, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                var role = new IdentityRole()
                {
                    Name = "Admin"
                };
                
                //var role2 = new IdentityRole()
                //{
                //    Name = "Instructor"
                //};
                await roleManager.CreateAsync(role);

                // await roleManager.CreateAsync(role2);

            }


            if (!userManager.Users.Any())
            {

       


                var user = new AppUser()
                {
                    UserName = "admin2025",
                    FirstName = "Ahmed",
                    LastName = "Admin",
                    Email = "admin2025@gmail.com",
                    PhoneNumber = "010063705879",
                   
                };





                var result = await userManager.CreateAsync(user, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    await userManager.ConfirmEmailAsync(user, token);
                }
                //foreach (var u in users)
                //{
                //    await userManager.CreateAsync(u, "Password123!");
                //    var token = await userManager.GenerateEmailConfirmationTokenAsync(u);
                //    await userManager.ConfirmEmailAsync(u, token);
                //}



            }
            return application;
        }
    }
}
