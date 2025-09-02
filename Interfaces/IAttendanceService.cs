using Mawared.DTOs.Attenance;

namespace Mawared.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> CheckInAsync(AttendanceCreateDto dto);
        Task<AttendanceResponseDto> CheckOutAsync(Guid attendanceId, AttendanceUpdateDto dto);

        Task<AttendanceResponseDto> BreakInAsync(Guid attendanceId, BreakDto dto);
        Task<AttendanceResponseDto> BreakOutAsync(Guid attendanceId, BreakDto dto);

        Task<AttendanceResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<AttendanceResponseDto>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<AttendanceResponseDto>> GetWithFiltersAsync(AttendanceFilterDto filter);
        Task<AttendanceResponseDto> GetTodayAttendanceAsync(Guid employeeId);

        Task<bool> DeleteAsync(Guid id);
        Task<bool> HasCheckedInTodayAsync(Guid employeeId);
        Task<bool> HasCheckedOutTodayAsync(Guid employeeId);

        Task<AttendanceSummaryDto> GetSummaryAsync(Guid employeeId, DateTime from, DateTime to);
    }

}
