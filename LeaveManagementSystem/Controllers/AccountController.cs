using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        // 1. Identity services for handling login & user operations
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        // 2. Constructor → Dependency Injection of Identity services
        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {

            _signInManager = signInManager;
            _userManager = userManager;
        }

        // -------------------- LOGIN --------------------

        // 3. GET: Shows the Login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 4. POST: Handles login form submission
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            // 5. Check if form data is valid (validation rules from ViewModel)
            if (ModelState.IsValid)
            {

                // 6. Attempt to sign in user using email & password
                var result = await _signInManager.PasswordSignInAsync(
                    loginViewModel.Email,
                    loginViewModel.Password,
                    loginViewModel.RememberMe,
                    lockoutOnFailure: false
                );

                // 7. If login is successful
                if (result.Succeeded)
                {
                    // 8. Fetch user from database using email
                    var userExists = await _userManager.FindByEmailAsync(loginViewModel.Email);

                    if (userExists != null)
                    {

                        // 9. Get roles assigned to the user
                        var userRole = await _userManager.GetRolesAsync(userExists);

                        // 10. Role-based redirection
                        if (userRole.Contains("Admin"))
                        {
                            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                        }
                        if (userRole.Contains("Employee"))
                        {
                            return RedirectToAction("Index", "Dashboard", new { area = "Employee" });
                        }
                        if (userRole.Contains("Manager"))
                        {
                            return RedirectToAction("Index", "Dashboard", new { area = "Manager" });
                        }
                    }
                }
            }

            // 11. If login fails → show error message
            ModelState.AddModelError("", "Invalid Email or Password");

            // 12. Return same view with entered data
            return View(loginViewModel);
        }

        // -------------------- LOGOUT --------------------

        // 13. Logs out the current user
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // 14. Clears authentication session/cookie
            await _signInManager.SignOutAsync();

            // 15. Redirect to Home page after logout
            return RedirectToAction("Index", "Home");
        }
    }
}