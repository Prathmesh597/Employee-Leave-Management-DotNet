using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LeaveManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LeaveTypeController : Controller
    {

        //1. Inject AppDbContext
        private readonly AppDbContext _appDbContext;

        public LeaveTypeController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        //2. Get All Leave ypes
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var getAll = await _appDbContext.LeaveTypes
              .Select(l => new LeaveTypeViewModel
              {
                  Id = l.Id,
                  Name = l.Name,
                  DaysAllowed = l.DaysAllowed
              }).ToListAsync();

            return View(getAll);
        }

        //3. Add new Leave Type
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeaveTypeViewModel leaveTypeViewModel)
        {
            if (ModelState.IsValid)
            {
                var leave = new LeaveType
                {
                    Name = leaveTypeViewModel.Name,
                    DaysAllowed = leaveTypeViewModel.DaysAllowed
                };

                _appDbContext.LeaveTypes.Add(leave);
                await _appDbContext.SaveChangesAsync();

                return RedirectToAction("Index");

            }
            return View(leaveTypeViewModel);
        }

        //4. Update Leave Type by Id
        [HttpGet]
        public async Task<IActionResult> Edit(int? Id)
        {
            if (Id <= 0) return NotFound();

            var find = await _appDbContext.LeaveTypes.FindAsync(Id);

            if(find == null) return NotFound();

            var leave = new LeaveTypeViewModel
            {
                Id = find.Id,
                Name = find.Name,
                DaysAllowed = find.DaysAllowed
            };

            return View(leave);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int? Id, LeaveTypeViewModel leaveTypeViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(leaveTypeViewModel);
            }

            var existing = await _appDbContext.LeaveTypes.FindAsync(Id);

            if (existing == null) return NotFound();

            existing.Name = leaveTypeViewModel.Name;
            existing.DaysAllowed = leaveTypeViewModel.DaysAllowed;

            await _appDbContext.SaveChangesAsync(); 

            return RedirectToAction("Index");
        }


        //5. Delete Leave Type by Id
        [HttpPost]
        public async Task<IActionResult> Delete(int? Id)
        {
            if (Id <= 0) return NotFound();

            var find = await _appDbContext.LeaveTypes.FindAsync(Id);

            if (find == null) return NotFound();

            _appDbContext.LeaveTypes.Remove(find);

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
