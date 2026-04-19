using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveBalance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; }
        public ApplicationUser Employee { get; set; } = null!;

        [Required]
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;

        public int TotalAllocated { get; set; }

        [Display(Name ="Used Leaves")]
        public int Used { get; set; }

        public int Remaining => TotalAllocated - Used;

    }
}
