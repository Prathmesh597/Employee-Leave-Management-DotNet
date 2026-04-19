using System.ComponentModel.DataAnnotations;
using LeaveManagementSystem.Models.enums;

namespace LeaveManagementSystem.Models
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; }
        public ApplicationUser Employee { get; set; } = null!;

        [Required]
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;


        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.Pending;

        public string? ApprovedById { get; set; }
        public ApplicationUser? ApprovedBy { get; set; }

        [Display(Name = "Manager comment")]
        public string? Comments { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

}
