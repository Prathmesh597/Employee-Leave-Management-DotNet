using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class DepartmentViewModel
    {
        
        public int? Id { get; set; }

        [Required]
        [Display(Name="Department Name")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
