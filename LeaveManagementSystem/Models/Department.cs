using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;


        public ICollection<ApplicationUser>? ApplicationUsers { get; set; }
    }
}
