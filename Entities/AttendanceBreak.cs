namespace Mawared.Entities
{
    public class AttendanceBreak
    {
        public Guid Id { get; set; }
        public Guid AttendanceId { get; set; }
        public Attendance Attendance { get; set; }

        public DateTime BreakInTime { get; set; }
        public DateTime? BreakOutTime { get; set; }

        public string? Reason { get; set; }
        public string? Location { get; set; }
    }

}
