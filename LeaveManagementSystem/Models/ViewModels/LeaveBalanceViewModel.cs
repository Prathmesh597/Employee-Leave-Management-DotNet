namespace LeaveManagementSystem.Models.ViewModels
{
    public class LeaveBalanceViewModel
    {
        public string LeaveTypeName { get; set; } = string.Empty;

        public int TotalAllocated { get; set; }

        public int Used {  get; set; }

        public int Remaining => TotalAllocated - Used;
    }
}
