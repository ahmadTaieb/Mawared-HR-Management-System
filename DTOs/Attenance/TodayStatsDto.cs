namespace Mawared.DTOs.Attenance
{
    public class TodayStatsDto
    {
        public string FirstIn { get; set; }
        public string Checkout { get; set; }
        public string WorkDuration { get; set; }
        public string Difference { get; set; }
        public string AvgTime { get; set; }
        public string Status { get; set; }
    }

        public class MonthlyReportDto
        {
            public int TotalWorkingDays { get; set; }
            public int LateDays { get; set; }
            public int AbsentDays { get; set; }
            public double TotalHours { get; set; }
            public double AverageHoursPerDay { get; set; }
            public List<DailyAttendanceDto> DailyRecords { get; set; } = new();
        }

        public class DailyAttendanceDto
        {
            public DateTime Date { get; set; }
            public string CheckIn { get; set; }
            public string CheckOut { get; set; }
            public string Status { get; set; }
            public string WorkHours { get; set; }
        }
    
}
