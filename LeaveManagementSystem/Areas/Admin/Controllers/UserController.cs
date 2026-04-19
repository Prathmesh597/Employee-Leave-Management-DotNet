using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _appDbContext;

        public UserController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, AppDbContext appDbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _appDbContext = appDbContext;
        }


        //1. get All Users
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //get list of all Users
            // .Users -> select *
            var getAll = await _userManager.Users.ToListAsync();

            //create new empty List of Type DisplayUsersViewModel
            List<DisplayUsersViewModel> usersList = new List<DisplayUsersViewModel>();


            // loop on List of Users and Get Roles and Departments
            foreach (var user in getAll)
            {

                // Get all Roles
                var roles = await _userManager.GetRolesAsync(user);

                //get first role or null
                var roleName = roles.FirstOrDefault();

                //to store department name
                string? deptName = null;


                if (user.DepartmentId != null)
                {
                    // fetch the FULL department object by Id
                    var dept = await _appDbContext.Departments.FindAsync(user.DepartmentId);

                    // get only department name
                    deptName = dept?.Name;
                }

                //convert and add Model(Department) -> ModeView(DisplayUsersViewModel)
                usersList.Add(new DisplayUsersViewModel
                {
                    Id = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    Email = user.Email ?? "",
                    Role = roleName,
                    DepartmentName = deptName ?? "N/A"

                });

            }

            //return list
            return View(usersList);
        }


        //2. Create new User
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            // Get all departments and convert to SelectListItem
            var deptNames = await _appDbContext.Departments
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                }).ToListAsync();

            // Get all roles from RoleManager
            var roles = await _roleManager.Roles
                .Select(r => new SelectListItem
                {
                    Value = r.Name,
                    Text = r.Name
                }).ToListAsync();

            // Add roles and Department Names to ViewModel
            var viewModel = new CreateUserViewModel
            {
                Departments = deptNames,
                Roles = roles
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel createUserViewModel)
        {
            if (!ModelState.IsValid)
            {

                // Get all departments and convert to SelectListItem
                var deptNames = await _appDbContext.Departments
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.Name
                    }).ToListAsync();

                // Get all roles from RoleManager
                var roles = await _roleManager.Roles
                    .Select(r => new SelectListItem
                    {
                        Value = r.Name,
                        Text = r.Name
                    }).ToListAsync();

                // Add roles and Department Names to ViewModel
                createUserViewModel.Departments = deptNames;
                createUserViewModel.Roles = roles;


                return View(createUserViewModel);
            }

            //Create ApplicationUser object
            var newUser = new ApplicationUser
            {
                FirstName = createUserViewModel.FirstName,
                LastName = createUserViewModel.LastName,
                Email = createUserViewModel.Email,
                UserName = createUserViewModel.Email,
                DepartmentId = createUserViewModel.DepartmentId,
                DateOfJoining = createUserViewModel.DateOfJoining,
                EmailConfirmed = true
            };

            //Create user with password
            var res = await _userManager.CreateAsync(newUser, createUserViewModel.Password);

            //If succeeded, assign role
            if (res.Succeeded)
            {

                await _userManager.AddToRoleAsync(newUser, createUserViewModel.RoleName);

                // Create LeaveBalance only for Employees
                if (createUserViewModel.RoleName == "Employee")
                {
                    var leaveTypes = await _appDbContext.LeaveTypes.ToListAsync();
                    foreach (var leaveType in leaveTypes)
                    {
                        var leaveBalance = new LeaveBalance
                        {
                            EmployeeId = newUser.Id,
                            LeaveTypeId = leaveType.Id,
                            TotalAllocated = leaveType.DaysAllowed,
                            Used = 0
                        };
                        _appDbContext.LeaveBalances.Add(leaveBalance);
                    }
                    await _appDbContext.SaveChangesAsync();
                }

                return RedirectToAction("Index");
            }

            foreach (var error in res.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(createUserViewModel);

        }



        //3. Edit User by Id
        [HttpGet]
        public async Task<IActionResult> Edit(string Id)
        {
            //find whole obj by id
            var findbyId = await _userManager.FindByIdAsync(Id);

            if (findbyId == null) return NotFound();

            // get only role
            var find = await _userManager.GetRolesAsync(findbyId);

            var findUser = find.FirstOrDefault();

            var model = new EditUserViewModel
            {
                Id = findbyId.Id,
                FirstName = findbyId.FirstName,
                LastName = findbyId.LastName,
                Email = findbyId.Email,
                RoleName = findUser,
                DepartmentId = findbyId.DepartmentId

            };

            model.Departments = await _appDbContext.Departments
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                }).ToListAsync();

            model.Roles = _roleManager.Roles
                .Select(r => new SelectListItem
                {

                    Value = r.Name,
                    Text = r.Name

                }).ToList();

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(string Id, EditUserViewModel editUserViewModel)
        {
            //find whole obj by id
            var findbyId = await _userManager.FindByIdAsync(Id);

            if (findbyId == null) return NotFound();

            if(!string .IsNullOrEmpty(editUserViewModel.FirstName)) findbyId.FirstName = editUserViewModel.FirstName;

            if (!string.IsNullOrEmpty(editUserViewModel.LastName)) findbyId.LastName = editUserViewModel.LastName;

            if (!string.IsNullOrEmpty(editUserViewModel.Email))
            {
                findbyId.Email = editUserViewModel.Email;
                findbyId.UserName = editUserViewModel.Email;
            }

            if(editUserViewModel.DepartmentId != null) findbyId.DepartmentId = editUserViewModel.DepartmentId;

            if (!string.IsNullOrEmpty(editUserViewModel.RoleName))
            {
                var currentRoles = await _userManager.GetRolesAsync(findbyId);
                await _userManager.RemoveFromRolesAsync(findbyId, currentRoles);
                await _userManager.AddToRoleAsync(findbyId, editUserViewModel.RoleName);
            }

            await _userManager.UpdateAsync(findbyId);

            return RedirectToAction("Index");
        }

        //4. Delete User by Id, avoid self deleting
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            // 1. Find user by Id
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // 2. Check self-deletion
            var currentUserId = _userManager.GetUserId(User);
            if (id == currentUserId)
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(Index));
            }

            // 3. Use _userManager.DeleteAsync(user)
            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "User deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Error occurred while deleting user.";
            }

            // 4. Redirect to Index
            return RedirectToAction("Index");
        }

    }
}
