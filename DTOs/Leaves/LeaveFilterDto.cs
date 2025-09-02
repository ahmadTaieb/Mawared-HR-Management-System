using Mawared.Entities;

namespace Mawared.DTOs.Leaves
{
    public class LeaveFilterDto
    {
        public Guid? EmployeeId { get; set; }
        public LeaveStatus? Status { get; set; }
        public LeaveType? LeaveType { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
