using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class CreateUserViewModel
    {
        [Required]
        [StringLength(20)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string LastName { get; set; }= string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Join")]
        public DateTime DateOfJoining { get; set; } = DateTime.UtcNow;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        public int? DepartmentId { get; set; }

        [Required]
        public string RoleName { get; set; } = string.Empty;

        public IEnumerable<SelectListItem>? Departments { get; set; }
        public IEnumerable<SelectListItem>? Roles { get; set; }


    }
}
