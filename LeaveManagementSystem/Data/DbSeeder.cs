using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace LeaveManagementSystem.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            //1.we store role names in a list
            var roles = new List<string> { "Admin", "Employee", "Manager" };

            //2.  Loop Through Each Role
            foreach (var role in roles) {

                //3. Check If Role Exists
                if(!await roleManager.RoleExistsAsync(role))
                {
                    //4. Create If Not Exists
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }// #End of loop

            var adminEmail = "admin@gmail.com";
            var adminPassword = "Admin@123";

            //5.  Check if admin exists
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            //6. If null, create the user
            if (adminUser == null) {

                //7. Create Custom User Object
                ApplicationUser applicationUser = new ApplicationUser()
                {
                    FirstName = "System",
                    LastName = "Admin",
                    Email = adminEmail,
                    UserName = adminEmail,
                    DepartmentId = null,
                    DateOfJoining = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                //8. Create the user
                var result = await userManager.CreateAsync(applicationUser, adminPassword);

                //9.  Assign Admin role if creation succeeded
                if (result.Succeeded) {
                    await userManager.AddToRoleAsync(applicationUser, "Admin");
                }

            }
        }
    }
}
