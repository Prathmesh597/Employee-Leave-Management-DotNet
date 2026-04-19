using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.enums;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Areas.Employee.Controllers
{
    [Area("Employee")]
    [Authorize(Roles = "Employee")]
    public class LeaveController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public LeaveController(AppDbContext appDbContext, UserManager<ApplicationUser> userManager)
        {
            _appDbContext = appDbContext;
            _userManager = userManager;
        }

        // ACTION 1 — Show all leave requests for current employee
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Step 1 — Get current logged in employee Id
            var currentUserId = _userManager.GetUserId(User);

            // Step 2 — Fetch only THIS employee's leave requests
            var leaveRequest = await _appDbContext.LeaveRequests
                 .Where(l => l.EmployeeId == currentUserId)
                 .Select(l => new LeaveRequestViewModel
                 {
                     Id = l.Id,
                     LeaveTypeName = l.LeaveType.Name,
                     StartDate = l.StartDate,
                     EndDate = l.EndDate,
                     Status = l.Status,
                     Reason = l.Reason,
                     Comments = l.Comments
                 }).ToListAsync();

            // Step 3 — Pass list to view
            return View(leaveRequest);
        }

        // ACTION 2 — Show Apply Leave form (GET)
        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            // Step 1 — Fetch all LeaveTypes for dropdown
            var leaveTypes = await _appDbContext.LeaveTypes
                .Select(l => new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.Name
                }).ToListAsync();

            // Step 2 — Create ViewModel with default dates
            var viewModel = new ApplyLeaveViewModel
            {
                LeaveTypes = leaveTypes,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            // Step 3 — Return form
            return View(viewModel);
        }

        // ACTION 3 — Process Apply Leave form (POST)
        [HttpPost]
        public async Task<IActionResult> Apply(ApplyLeaveViewModel applyLeaveViewModel)
        {
            // Step 1 — Check if EndDate is before StartDate
            if (applyLeaveViewModel.EndDate < applyLeaveViewModel.StartDate)
            {
                ModelState.AddModelError("", "End date cannot be before start date");

                // Repopulate dropdown before returning view
                applyLeaveViewModel.LeaveTypes = await _appDbContext.LeaveTypes
                    .Select(l => new SelectListItem
                    {
                        Value = l.Id.ToString(),
                        Text = l.Name
                    }).ToListAsync();

                return View(applyLeaveViewModel);
            }

            if (ModelState.IsValid)
            {
                // Step 2 — Get current logged in employee Id
                var currentUserId = _userManager.GetUserId(User);
                if (currentUserId == null) return Unauthorized();

                // Step 3 — Calculate how many days employee is requesting
                var requestedDays = (applyLeaveViewModel.EndDate - applyLeaveViewModel.StartDate).Days + 1;

                // Step 4 — Find employee's leave balance for selected leave type
                var leaveBalance = await _appDbContext.LeaveBalances
                    .FirstOrDefaultAsync(lb => lb.EmployeeId == currentUserId
                                             && lb.LeaveTypeId == applyLeaveViewModel.LeaveTypeId);

                // Step 5 — Check if employee has enough balance remaining
                if (leaveBalance == null || leaveBalance.Remaining < requestedDays)
                {
                    ModelState.AddModelError("", $"Insufficient balance. You have {leaveBalance?.Remaining ?? 0} days remaining.");

                    // Repopulate dropdown before returning view
                    applyLeaveViewModel.LeaveTypes = await _appDbContext.LeaveTypes
                        .Select(l => new SelectListItem
                        {
                            Value = l.Id.ToString(),
                            Text = l.Name
                        }).ToListAsync();

                    return View(applyLeaveViewModel);
                }

                // Step 6 — Create LeaveRequest object
                var leaveRequest = new LeaveRequest
                {
                    EmployeeId = currentUserId,
                    LeaveTypeId = applyLeaveViewModel.LeaveTypeId ?? 0,
                    StartDate = applyLeaveViewModel.StartDate,
                    EndDate = applyLeaveViewModel.EndDate,
                    Reason = applyLeaveViewModel.Reason,
                    Status = LeaveRequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                // Step 7 — Save leave request to database
                _appDbContext.LeaveRequests.Add(leaveRequest);
                await _appDbContext.SaveChangesAsync();

                // Step 8 — Redirect to leave history
                return RedirectToAction("Index");
            }

            // Step 9 — If ModelState invalid, repopulate dropdown and return form
            applyLeaveViewModel.LeaveTypes = await _appDbContext.LeaveTypes
                .Select(l => new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.Name
                }).ToListAsync();

            return View(applyLeaveViewModel);
        }

        // ACTION 4 — Cancel a pending leave request
        [HttpPost]
        public async Task<IActionResult> Cancel(int Id)
        {
            // Step 1 — Find leave request by Id
            var leaveRequest = await _appDbContext.LeaveRequests.FindAsync(Id);
            if (leaveRequest == null) return NotFound();

            // Step 2 — Get current user Id
            var currentUserId = _userManager.GetUserId(User);

            // Step 3 — Security check: make sure this request belongs to current employee
            if (leaveRequest.EmployeeId != currentUserId) return Forbid();

            // Step 4 — Only allow cancelling Pending requests
            if (leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                return RedirectToAction("Index");
            }

            // Step 5 — Delete and save
            _appDbContext.LeaveRequests.Remove(leaveRequest);
            await _appDbContext.SaveChangesAsync();

            // Step 6 — Go back to leave history
            return RedirectToAction("Index");
        }
    }
}