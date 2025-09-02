using Mawared.Entities;

namespace Mawared.DTOs.Leaves
{
    public class LeaveRequestResponseDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public LeaveType LeaveType { get; set; }
        public string LeaveTypeName { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }

        public LeaveStatus Status { get; set; }
        public string StatusName { get; set; }

        public string Reason { get; set; }
        public string? RejectionReason { get; set; }

        public DateTime RequestDate { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string? ApprovedByName { get; set; }

        public string? AttachmentUrl { get; set; }
        public string? MedicalReportUrl { get; set; }

        public bool IsHalfDay { get; set; }
        public string? ContactNumber { get; set; }
    }
}
