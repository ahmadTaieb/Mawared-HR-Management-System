namespace Mawared.DTOs.Leaves
{
    public class LeaveReportDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public int TotalRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int PendingRequests { get; set; }
        public int CancelledRequests { get; set; }

        public int TotalDaysTaken { get; set; }
        public int SickDays { get; set; }
        public int AnnualDays { get; set; }
        public int EmergencyDays { get; set; }
        public int MaternityDays { get; set; }
        public int UnpaidDays { get; set; }
    }
}
