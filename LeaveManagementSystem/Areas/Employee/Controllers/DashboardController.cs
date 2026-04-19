using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class DashboardController : Controller
    {

        private readonly AppDbContext _appDbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(AppDbContext appDbContext, UserManager<ApplicationUser> userManager)
        {
            _appDbContext = appDbContext;
            _userManager = userManager;
        }

        public async Task <IActionResult> Index()
        {

            var currentUserId = _userManager.GetUserId(User);

            var balances = await _appDbContext.LeaveBalances
                .Where(lb => lb.EmployeeId == currentUserId)
                .Select(lb => new LeaveBalanceViewModel
                {
                    LeaveTypeName = lb.LeaveType.Name,
                    TotalAllocated = lb.TotalAllocated,
                    Used = lb.Used
                }).ToListAsync();

            return View(balances);
        }
    }
}
