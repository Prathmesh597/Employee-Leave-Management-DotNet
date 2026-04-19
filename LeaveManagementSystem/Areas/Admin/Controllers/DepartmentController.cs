using LeaveManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LeaveManagementSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models;

namespace LeaveManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {

        //1. Inject AppDbContext
        private readonly AppDbContext _appDbContext;

        public DepartmentController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        //2. Get All Departments
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var getAll = await _appDbContext.Departments
                .Select(d => new DepartmentViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                }).ToListAsync();

            return View(getAll);
        }

        //3. Add new Department
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel departmentViewModel)
        {
            if (ModelState.IsValid)
            {
                var dept = new Department
                {
                    Name = departmentViewModel.Name
                };

                _appDbContext.Departments.Add(dept);
                await _appDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(departmentViewModel);
        }


        //4. Update Department by Id
        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {

            if (Id <= 0) return NotFound();

            var findById = await _appDbContext.Departments.FindAsync(Id);

            if (findById == null) return NotFound();

            var viewModel = new DepartmentViewModel
            {

                Id = findById.Id,
                Name = findById.Name
            };
            return View(viewModel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, DepartmentViewModel departmentViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(departmentViewModel);
            }
            if (Id != departmentViewModel.Id) return NotFound();


            var existingDept = await _appDbContext.Departments.FindAsync(Id);

            if (existingDept == null) return NotFound();

            existingDept.Name = departmentViewModel.Name;

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");

        }


        //5. Delete Department by Id
        [HttpPost]
        public async Task<IActionResult> Delete(int Id) {

            if (Id <= 0) return NotFound();

            var find = await _appDbContext.Departments.FindAsync(Id);

            if(find == null) return NotFound();

            _appDbContext.Departments.Remove(find);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
