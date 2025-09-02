using Mawared.Data;
using Mawared.DTOs.Attenance;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly DataContext _context;
    private readonly ILogger<AttendanceRepository> _logger;

    public AttendanceRepository(DataContext context, ILogger<AttendanceRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Attendance

    public async Task<Attendance> GetByIdAsync(Guid id)
    {
        try
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .Include(a => a.Breaks)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting attendance by ID: {Id}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Attendance>> GetAllAsync()
    {
        try
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .Include(a => a.Breaks)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all attendances");
            throw;
        }
    }

    public async Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(Guid employeeId)
    {
        try
        {
            return await _context.Attendances
                .Where(a => a.EmployeeId == employeeId)
                .Include(a => a.Employee)
                .Include(a => a.Breaks)
                .OrderByDescending(a => a.CheckInTime)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting attendances for employee: {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<IEnumerable<Attendance>> GetWithFiltersAsync(AttendanceFilterDto filter)
    {
        try
        {
            var query = _context.Attendances
                .Include(a => a.Employee)
                .Include(a => a.Breaks)
                .AsQueryable();

            if (filter.EmployeeId.HasValue)
                query = query.Where(a => a.EmployeeId == filter.EmployeeId.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(a => a.CheckInTime.Date >= filter.FromDate.Value.Date);

            if (filter.ToDate.HasValue)
                query = query.Where(a => a.CheckInTime.Date <= filter.ToDate.Value.Date);

            if (filter.Status.HasValue)
                query = query.Where(a => a.Status == filter.Status.Value);

            return await query.OrderByDescending(a => a.CheckInTime).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting attendances with filters");
            throw;
        }
    }

    public async Task<Attendance> GetTodayAttendanceAsync(Guid employeeId)
    {
        try
        {
            var today = DateTime.Today;
            return await _context.Attendances
                .Include(a=>a.Employee)
                .Include(a => a.Breaks)
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId &&
                                          a.CheckInTime.Date == today);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting today's attendance for employee: {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task AddAsync(Attendance attendance)
    {
        try
        {
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding attendance");
            throw;
        }
    }

    public async Task UpdateAsync(Attendance attendance)
    {
        try
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating attendance: {Id}", attendance.Id);
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var attendance = await GetByIdAsync(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting attendance: {Id}", id);
            throw;
        }
    }

    public async Task<bool> HasCheckedInTodayAsync(Guid employeeId)
    {
        try
        {
            var today = DateTime.Today;

            return await _context.Attendances
                .AnyAsync(a => a.EmployeeId == employeeId &&
                               a.CheckInTime.Date == today);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if employee has checked in today: {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<bool> HasCheckedOutTodayAsync(Guid employeeId)
    {
        try
        {
            var today = DateTime.Today;
            return await _context.Attendances
                .AnyAsync(a => a.EmployeeId == employeeId &&
                               a.CheckInTime.Date == today &&
                               a.CheckOutTime.HasValue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if employee has checked out today: {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<IEnumerable<Attendance>> GetRangeAsync(Guid employeeId, DateTime from, DateTime to)
    {
        try
        {
            return await _context.Attendances
                .Where(a => a.EmployeeId == employeeId &&
                            a.CheckInTime.Date >= from.Date &&
                            a.CheckInTime.Date <= to.Date)
                .Include(a => a.Breaks)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting attendance range for employee: {EmployeeId}", employeeId);
            throw;
        }
    }

    #endregion

    #region Breaks

    public async Task AddBreakAsync(AttendanceBreak breakRecord)
    {
        try
        {
            await _context.AttendanceBreaks.AddAsync(breakRecord);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding break for attendance: {AttendanceId}", breakRecord.AttendanceId);
            throw;
        }
    }

    public async Task<AttendanceBreak?> GetLastOpenBreakAsync(Guid attendanceId)
    {
        try
        {
            return await _context.AttendanceBreaks
                .Where(b => b.AttendanceId == attendanceId && b.BreakOutTime == null)
                .OrderByDescending(b => b.BreakInTime)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting last open break for attendance: {AttendanceId}", attendanceId);
            throw;
        }
    }

    public async Task UpdateBreakAsync(AttendanceBreak breakRecord)
    {
        try
        {
            _context.AttendanceBreaks.Update(breakRecord);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating break: {BreakId}", breakRecord.Id);
            throw;
        }
    }

    #endregion
}
