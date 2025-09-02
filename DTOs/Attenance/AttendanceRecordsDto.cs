namespace Mawared.DTOs.Attenance
{
   
        public class AttendanceRecordsDto
        {
            public List<AttendanceRecordDto> Records { get; set; } = new();
            public int TotalCount { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        }

        public class AttendanceRecordDto
        {
            public DateTime Date { get; set; }
            public string Day { get; set; }
            public string CheckIn { get; set; }
            public string CheckOut { get; set; }
            public string Status { get; set; }
            public string WorkHours { get; set; }
            public string Location { get; set; }
        }
    
}
