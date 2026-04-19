using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class LeaveTypeViewModel
    {
        public int? Id { get; set; }

        [Required]
        [Display(Name="Leave Type Name")]
        [StringLength(50)]

        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1,365)]
        public int DaysAllowed { get; set; }
    }
}
