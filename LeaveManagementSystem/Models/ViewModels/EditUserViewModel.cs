using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class EditUserViewModel
    {

        public string Id { get; set; } = string.Empty;


        [StringLength(20)]
        public string? FirstName { get; set; } = string.Empty;


        [StringLength(20)]
        public string? LastName { get; set; } = string.Empty;


        public int? DepartmentId { get; set; }


        [StringLength(10)]
        public string? RoleName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; } = string.Empty;


        public IEnumerable<SelectListItem>? Departments { get; set; }
        
        public IEnumerable<SelectListItem>? Roles { get; set; }
    }
}
