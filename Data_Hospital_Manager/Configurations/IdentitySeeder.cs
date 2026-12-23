using Data_Hospital_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital_Manager.Configurations
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Admin", "Doctor", "Patient" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }
        public static async Task SeedAdminAsync(UserManager<User>userManager,string password)
        {
            var adminUsername = "admin";
            var adminEmail="admin@admin.com";
            var user=await userManager.FindByNameAsync(adminUsername);
            if (user == null)
            {
                user = new User
                { 
                UserName = adminUsername,
                Email = adminEmail,
                FirstName = adminUsername,
                LastName = adminUsername
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {//PUT A NUMBER, LINE AND CAPITAL LETTER TO PASSWORD
                    throw new Exception("Admin creating fail");
                }
                var roleResult = await userManager.AddToRoleAsync(user,"Admin");
                if (!roleResult.Succeeded) 
                {
                    throw new Exception("Admin role assignment failed");
                }
            }
            else if(!await userManager.IsInRoleAsync(user,"Admin"))
            {
                throw new Exception("Admin username is already taken");
            }
        }
    }
}
