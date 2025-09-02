using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Attenance
{
    // DTOs/Attendance/AttendanceCreateDto.cs
    public class AttendanceCreateDto
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public DateTime CheckInTime { get; set; }

        public string Location { get; set; }
    }

    // DTOs/Attendance/AttendanceUpdateDto.cs
    public class AttendanceUpdateDto
    {
        [Required]
        public DateTime CheckOutTime { get; set; }

        public string Location { get; set; }
    }

    // DTOs/Attendance/AttendanceResponseDto.cs
    public class AttendanceResponseDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public AttendanceStatus Status { get; set; }
        public string StatusName { get; set; }
        public string Location { get; set; }
        public TimeSpan? WorkDuration { get; set; }
        public List<BreakDto> Breaks { get; set; } = new();
        public TimeSpan ExpectedStartTime { get; set; }
        public TimeSpan ExpectedEndTime { get; set; }
        public int AllowedBreakMinutes { get; set; }


    }
    


    // DTOs/Attendance/AttendanceFilterDto.cs
    public class AttendanceFilterDto
    {
        public Guid? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public AttendanceStatus? Status { get; set; }
    }
}
