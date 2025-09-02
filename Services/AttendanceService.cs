using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Attenance;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly ICompanyPolicyRepository _policyRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AttendanceService> _logger;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            ICompanyPolicyRepository policyRepository,
            IMapper mapper,
            ILogger<AttendanceService> logger)
        {
            _attendanceRepository = attendanceRepository;
            _policyRepository = policyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        #region Helpers

        private async Task<AttendanceResponseDto> MapToResponseDtoAsync(Attendance attendance)
        {
            var dto = _mapper.Map<AttendanceResponseDto>(attendance);

            if (dto.CheckOutTime.HasValue)
                dto.WorkDuration = dto.CheckOutTime.Value - dto.CheckInTime;

            var companyId = attendance.Employee?.CompanyId;
            if (companyId != null)
            {
                var workingHoursPolicy = await _policyRepository.GetByKeyAsync(companyId.Value, "WorkingHours");
                if (workingHoursPolicy != null)
                {
                    var parts = workingHoursPolicy.Value.Split('-');
                    if (parts.Length == 2 &&
                        TimeSpan.TryParse(parts[0], out var startTime) &&
                        TimeSpan.TryParse(parts[1], out var endTime))
                    {
                        dto.ExpectedStartTime = startTime;
                        dto.ExpectedEndTime = endTime;
                    }
                }

                var breakPolicy = await _policyRepository.GetByKeyAsync(companyId.Value, "BreakTime");
                if (breakPolicy != null && int.TryParse(breakPolicy.Value, out var breakMinutes))
                {
                    dto.AllowedBreakMinutes = breakMinutes;
                }
            }

            return dto;
        }

        #endregion

        #region Breaks

        public async Task<AttendanceResponseDto> BreakInAsync(Guid attendanceId, BreakDto dto)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(attendanceId);
            if (attendance == null)
                throw new KeyNotFoundException("Attendance record not found");

            var breakRecord = new AttendanceBreak
            {
                Id = Guid.NewGuid(),
                AttendanceId = attendanceId,
                BreakInTime = dto.BreakTime,
                Reason = dto.Reason,
                Location = dto.Location
            };

            await _attendanceRepository.AddBreakAsync(breakRecord);

            return await MapToResponseDtoAsync(attendance);
        }

        public async Task<AttendanceResponseDto> BreakOutAsync(Guid attendanceId, BreakDto dto)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(attendanceId);
            if (attendance == null)
                throw new KeyNotFoundException("Attendance record not found");

            var breakRecord = await _attendanceRepository.GetLastOpenBreakAsync(attendanceId);
            if (breakRecord == null)
                throw new InvalidOperationException("No active break found");

            breakRecord.BreakOutTime = dto.BreakTime;
            await _attendanceRepository.UpdateBreakAsync(breakRecord);

            return await MapToResponseDtoAsync(attendance);
        }

        #endregion

        #region Attendance

        public async Task<AttendanceResponseDto> CheckInAsync(AttendanceCreateDto dto)
        {
            if (await _attendanceRepository.HasCheckedInTodayAsync(dto.EmployeeId))
                throw new InvalidOperationException("Employee has already checked in today");

            var attendance = _mapper.Map<Attendance>(dto);

            await ApplyAttendancePolicies(attendance);
            await _attendanceRepository.AddAsync(attendance);

            return await MapToResponseDtoAsync(attendance);
        }

        public async Task<AttendanceResponseDto> CheckOutAsync(Guid attendanceId, AttendanceUpdateDto dto)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(attendanceId);
            if (attendance == null)
                throw new KeyNotFoundException("Attendance record not found");

            if (attendance.CheckOutTime.HasValue)
                throw new InvalidOperationException("Employee has already checked out");

            attendance.CheckOutTime = dto.CheckOutTime;
            attendance.Location = dto.Location ?? attendance.Location;

            await UpdateAttendanceStatus(attendance);
            await _attendanceRepository.UpdateAsync(attendance);

            return await MapToResponseDtoAsync(attendance);
        }

        public async Task<AttendanceResponseDto> GetByIdAsync(Guid id)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);
            if (attendance == null)
                throw new KeyNotFoundException("Attendance record not found");

            return await MapToResponseDtoAsync(attendance);
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetByEmployeeIdAsync(Guid employeeId)
        {
            var attendances = await _attendanceRepository.GetByEmployeeIdAsync(employeeId);
            var result = new List<AttendanceResponseDto>();

            foreach (var att in attendances)
                result.Add(await MapToResponseDtoAsync(att));

            return result;
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetWithFiltersAsync(AttendanceFilterDto filter)
        {
            var attendances = await _attendanceRepository.GetWithFiltersAsync(filter);
            var result = new List<AttendanceResponseDto>();

            foreach (var att in attendances)
                result.Add(await MapToResponseDtoAsync(att));

            return result;
        }

        public async Task<AttendanceResponseDto> GetTodayAttendanceAsync(Guid employeeId)
        {
            var attendance = await _attendanceRepository.GetTodayAttendanceAsync(employeeId);
            if (attendance == null)
                throw new KeyNotFoundException("No attendance record found for today");

            return await MapToResponseDtoAsync(attendance);
        }

        #endregion

        #region Summary

        public async Task<AttendanceSummaryDto> GetSummaryAsync(Guid employeeId, DateTime from, DateTime to)
        {
            var attendances = await _attendanceRepository.GetRangeAsync(employeeId, from, to);

            var totalDays = (to.Date - from.Date).Days + 1;
            var presentDays = attendances.Count();
            var lateDays = attendances.Count(a => a.Status == AttendanceStatus.Late);
            var absentDays = totalDays - presentDays;

            double totalHours = attendances
                .Where(a => a.CheckOutTime.HasValue)
                .Sum(a => (a.CheckOutTime.Value - a.CheckInTime).TotalHours);

            double avgHours = presentDays > 0 ? totalHours / presentDays : 0;

            return new AttendanceSummaryDto
            {
                EmployeeId = employeeId,
                TotalDays = totalDays,
                PresentDays = presentDays,
                LateDays = lateDays,
                AbsentDays = absentDays,
                TotalHoursWorked = totalHours,
                AverageDailyHours = avgHours,
                AverageCheckInTime = presentDays > 0 ?
                    TimeSpan.FromTicks((long)attendances.Average(a => a.CheckInTime.TimeOfDay.Ticks)) : TimeSpan.Zero,
                AverageCheckOutTime = attendances.Any(a => a.CheckOutTime.HasValue) ?
                    TimeSpan.FromTicks((long)attendances.Where(a => a.CheckOutTime.HasValue).Average(a => a.CheckOutTime.Value.TimeOfDay.Ticks)) : TimeSpan.Zero
            };
        }

        #endregion

        #region Delete & Checks

        public async Task<bool> DeleteAsync(Guid id)
        {
            await _attendanceRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> HasCheckedInTodayAsync(Guid employeeId)
            => await _attendanceRepository.HasCheckedInTodayAsync(employeeId);

        public async Task<bool> HasCheckedOutTodayAsync(Guid employeeId)
            => await _attendanceRepository.HasCheckedOutTodayAsync(employeeId);

        #endregion

        #region Policies

        private async Task ApplyAttendancePolicies(Attendance attendance)
        {
            if (attendance.Employee?.CompanyId == null)
            {
                attendance.Status = AttendanceStatus.OnTime;
                return;
            }

            var companyId = attendance.Employee.CompanyId.Value;
            var workingHoursPolicy = await _policyRepository.GetByKeyAsync(companyId, "WorkingHours");
            var lateThresholdPolicy = await _policyRepository.GetByKeyAsync(companyId, "LateThreshold");

            if (workingHoursPolicy != null && lateThresholdPolicy != null)
            {
                var workingHours = workingHoursPolicy.Value.Split('-');
                if (workingHours.Length == 2 &&
                    TimeSpan.TryParse(workingHours[0], out var startTimeSpan))
                {
                    var startTime = DateTime.Today.Add(startTimeSpan);
                    var lateThreshold = int.Parse(lateThresholdPolicy.Value);

                    attendance.Status = attendance.CheckInTime > startTime.AddMinutes(lateThreshold)
                        ? AttendanceStatus.Late
                        : AttendanceStatus.OnTime;
                }
            }
            else
            {
                attendance.Status = AttendanceStatus.OnTime;
            }
        }

        private async Task UpdateAttendanceStatus(Attendance attendance)
        {
            if (attendance.Employee?.CompanyId == null || !attendance.CheckOutTime.HasValue)
                return;

            var companyId = attendance.Employee.CompanyId.Value;
            var earlyDeparturePolicy = await _policyRepository.GetByKeyAsync(companyId, "EarlyDepartureThreshold");

            if (earlyDeparturePolicy != null)
            {
                var workingHoursPolicy = await _policyRepository.GetByKeyAsync(companyId, "WorkingHours");
                if (workingHoursPolicy != null)
                {
                    var workingHours = workingHoursPolicy.Value.Split('-');
                    if (workingHours.Length == 2 &&
                        TimeSpan.TryParse(workingHours[1], out var endTimeSpan))
                    {
                        var endTime = DateTime.Today.Add(endTimeSpan);
                        var earlyThreshold = int.Parse(earlyDeparturePolicy.Value);

                        if (attendance.CheckOutTime < endTime.AddMinutes(-earlyThreshold))
                            attendance.Status = AttendanceStatus.Late;
                    }
                }
            }
        }

        #endregion
    }
}
