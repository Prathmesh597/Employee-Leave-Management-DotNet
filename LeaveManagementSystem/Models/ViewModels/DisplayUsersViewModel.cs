using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class DisplayUsersViewModel
    {
        [Display(Name = "User Id")]
        public string Id { get; set; } = string.Empty;
        
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Role { get; set; } = string.Empty;

        [Display(Name = "Department Name")]
        public string? DepartmentName { get; set; } = string.Empty;
    }
}
