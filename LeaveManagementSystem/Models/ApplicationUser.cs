using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class ApplicationUser: IdentityUser
    {
       
        [Required]
        [StringLength(20)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string LastName { get; set; } = string.Empty;

        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }

        [Required]
        public DateTime DateOfJoining { get; set; } 
    }
}
