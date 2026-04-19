using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models.enums;

namespace LeaveManagementSystem.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles = "Manager")]
    public class ManageLeaveController : Controller
    {

        private readonly AppDbContext _appDbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManageLeaveController(AppDbContext appDbContext, UserManager<ApplicationUser> userManager)
        {
            _appDbContext = appDbContext;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentManagerUser = await _userManager.GetUserAsync(User);

            if (currentManagerUser == null || currentManagerUser.DepartmentId == null)
            {
                return View(new List<ManageLeaveViewModel>());
            }

            var requests = await _appDbContext.LeaveRequests
               .Where(l => l.Employee.DepartmentId == currentManagerUser.DepartmentId)
               .Select(l => new ManageLeaveViewModel
               {
                   Id = l.Id,
                   EmployeeName = l.Employee.FirstName + " " + l.Employee.LastName,
                   LeaveTypeName = l.LeaveType.Name,
                   StartDate = l.StartDate,
                   EndDate = l.EndDate,
                   Status = l.Status,
                   Reason = l.Reason,
                   Comments = l.Comments
               }).ToListAsync();

            return View(requests);
        }


        [HttpPost]
        public async Task<IActionResult> Approve(int id, string? comments)
        {
            var leaveRequest = await _appDbContext.LeaveRequests.FindAsync(id);

            if(leaveRequest == null) return NotFound();

            var currentManagerId = _userManager.GetUserId(User);

            leaveRequest.Status = LeaveRequestStatus.Approved;
            leaveRequest.Comments = comments;
            leaveRequest.ApprovedById = currentManagerId;

            var leaveBalance = await _appDbContext.LeaveBalances
                .FirstOrDefaultAsync(lb => lb.EmployeeId == leaveRequest.EmployeeId
                             && lb.LeaveTypeId == leaveRequest.LeaveTypeId);

            if (leaveBalance != null)
            {
                var days = (leaveRequest.EndDate - leaveRequest.StartDate).Days + 1;
                leaveBalance.Used += days;
            }

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index"); 
        }

       

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string? comments)
        {
            var leaveRequest = await _appDbContext.LeaveRequests.FindAsync(id);

            if (leaveRequest == null) return NotFound();

            var currentManagerId = _userManager.GetUserId(User);

            leaveRequest.Status = LeaveRequestStatus.Rejected;
            leaveRequest.Comments = comments;
            leaveRequest.ApprovedById = currentManagerId;

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }




    }
}
