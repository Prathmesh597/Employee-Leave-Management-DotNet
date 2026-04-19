using LeaveManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models.ViewModels;
using LeaveManagementSystem.Models.enums;

namespace LeaveManagementSystem.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LeaveRecordsController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public LeaveRecordsController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var allLeaves = await _appDbContext.LeaveRequests
        .Select(l => new ManageLeaveViewModel
        {
            Id = l.Id,
            EmployeeName = l.Employee.FirstName+ " " +l.Employee.LastName,
            LeaveTypeName = l.LeaveType.Name,
            StartDate = l.StartDate,
            EndDate = l.EndDate,
            Status = l.Status,
            Reason = l.Reason,
            Comments = l.Comments
        }).ToListAsync();

            return View(allLeaves);
        }
    }
}
