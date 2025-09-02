using Mawared.DTOs;

namespace Mawared.Entities
{
    public class LeaveRequest
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public AppUser? Employee { get; set; }
        public LeaveType LeaveType { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public LeaveStatus Status { get; set; } 
        public string Reason { get; set; }
        public Guid? ApprovedById { get; set; }
        public AppUser ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime RequestDate { get; set; }
        public string AttachmentUrl { get; set; }
        public string MedicalReportUrl { get; set; }


    }

    public enum LeaveType
    {
        Annual = 1,
        Sick = 2,
        Emergency = 3,
        Maternity = 4,
        Unpaid = 5,
    }
    public enum LeaveRequestStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
