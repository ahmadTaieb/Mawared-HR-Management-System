
using Mawared.DTOs.Attenance;
using Mawared.Entities;
namespace Mawared.Interfaces
{
    

    public interface IAttendanceRepository
    {
        // 🟢 الحضور الأساسي
        Task<Attendance> GetByIdAsync(Guid id);
        Task<IEnumerable<Attendance>> GetAllAsync();
        Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<Attendance>> GetWithFiltersAsync(AttendanceFilterDto filter);
        Task<Attendance> GetTodayAttendanceAsync(Guid employeeId);
        Task AddAsync(Attendance attendance);
        Task UpdateAsync(Attendance attendance);
        Task DeleteAsync(Guid id);
        Task<bool> HasCheckedInTodayAsync(Guid employeeId);
        Task<bool> HasCheckedOutTodayAsync(Guid employeeId);

        Task<IEnumerable<Attendance>> GetRangeAsync(Guid employeeId, DateTime from, DateTime to);

        Task AddBreakAsync(AttendanceBreak breakRecord);
        Task<AttendanceBreak?> GetLastOpenBreakAsync(Guid attendanceId);
        Task UpdateBreakAsync(AttendanceBreak breakRecord);
    }



}
