namespace Mawared.Entities
{
    public class Attendance
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public AppUser? Employee { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public AttendanceStatus Status { get; set; } 
        public string Location { get; set; } // إحداثيات GPS أو اسم الموقع
        public ICollection<AttendanceBreak> Breaks { get; set; } = new List<AttendanceBreak>();
    }

    public enum AttendanceStatus
    {
        OnTime =1,
        Late =2,
        Absent=3
    }
}
