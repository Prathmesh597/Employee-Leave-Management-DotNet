using LeaveManagementSystem.Models.enums;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class LeaveRequestViewModel
    {
        public int Id { get; set; }

        public string LeaveTypeName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; } 
        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.Pending;
        public string Reason { get; set; } = string.Empty;
        public string? Comments { get; set; } = string.Empty;


    }
}
