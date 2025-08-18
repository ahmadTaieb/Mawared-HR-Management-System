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
        public LeaveRequestStatus Status { get; set; } 
        public string Reason { get; set; }
        public Guid? ApprovedById { get; set; }
        public AppUser ApprovedBy { get; set; }
    }

    public enum LeaveType
    {
        Annual = 1,
        Sick = 2,
        Emergency = 3
    }
    public enum LeaveRequestStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
