
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.ViewModels
{
    public class ApplyLeaveViewModel
    {
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Please select a start date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please select an end date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a leave type")]
        public int? LeaveTypeId { get; set; }

        public IEnumerable<SelectListItem>? LeaveTypes { get; set; }


    }
}
