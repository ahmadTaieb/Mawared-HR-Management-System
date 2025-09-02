namespace Mawared.DTOs.Attenance
{
    public class AttendanceSummaryDto
    {
        public Guid EmployeeId { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int LateDays { get; set; }
        public int AbsentDays { get; set; }
        public double TotalHoursWorked { get; set; } // مجموع الساعات
        public double AverageDailyHours { get; set; } // متوسط ساعات اليوم
        public TimeSpan AverageCheckInTime { get; set; }
        public TimeSpan AverageCheckOutTime { get; set; }
    }
}
