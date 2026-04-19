using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1,365)]
        public int DaysAllowed { get; set; }

        public ICollection<LeaveRequest>? LeaveRequests {  get; set; }

        public ICollection<LeaveBalance>? LeaveBalances { get; set; }

    }
}
