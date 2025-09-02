using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Leaves;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<LeaveService> _logger;
        private readonly IUserRepository _userRepository;

        public LeaveService(
            ILeaveRepository leaveRepository,
            IMapper mapper,
            ILogger<LeaveService> logger,
            IUserRepository userRepository)
        {
            _leaveRepository = leaveRepository;
            _mapper = mapper;
            _logger = logger;
            _userRepository = userRepository;
        }

        #region Requests

        public async Task<LeaveRequestResponseDto> CreateAsync(Guid employeeId, LeaveRequestCreateDto dto)
        {
            // صلاحية التواريخ
            if (dto.EndDate.Date < dto.StartDate.Date)
                throw new InvalidOperationException("EndDate cannot be before StartDate.");

            var leave = _mapper.Map<LeaveRequest>(dto);
            leave.EmployeeId = employeeId;
            leave.Status = LeaveStatus.Pending;
            leave.RequestDate = DateTime.UtcNow;

            await _leaveRepository.AddAsync(leave);
            return _mapper.Map<LeaveRequestResponseDto>(leave);
        }

        public async Task<LeaveRequestResponseDto> UpdateAsync(Guid requestId, LeaveRequestUpdateDto dto)
        {
            if (dto.EndDate.Date < dto.StartDate.Date)
                throw new InvalidOperationException("EndDate cannot be before StartDate.");

            var leave = await _leaveRepository.GetByIdAsync(requestId)
                        ?? throw new KeyNotFoundException("Leave request not found.");

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be updated.");

            leave.StartDate = dto.StartDate;
            leave.EndDate = dto.EndDate;
            leave.Reason = dto.Reason;
            leave.AttachmentUrl = dto.AttachmentUrl;
            leave.MedicalReportUrl = dto.MedicalReportUrl;

            await _leaveRepository.UpdateAsync(leave);
            return _mapper.Map<LeaveRequestResponseDto>(leave);
        }

        public async Task<bool> CancelAsync(Guid requestId)
        {
            var leave = await _leaveRepository.GetByIdAsync(requestId);
            if (leave == null) return false;

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be cancelled.");

            leave.Status = LeaveStatus.Cancelled;
            leave.ApprovalDate = null;
            leave.ApprovedById = null;
            leave.Reason = null;

            await _leaveRepository.UpdateAsync(leave);
            return true;
        }

        public async Task<LeaveRequestResponseDto> GetByIdAsync(Guid id)
        {
            var leave = await _leaveRepository.GetByIdAsync(id)
                        ?? throw new KeyNotFoundException("Leave request not found.");

            return _mapper.Map<LeaveRequestResponseDto>(leave);
        }

        public async Task<IEnumerable<LeaveRequestResponseDto>> GetByEmployeeIdAsync(Guid employeeId)
        {
            var leaves = await _leaveRepository.GetByEmployeeIdAsync(employeeId);
            return _mapper.Map<IEnumerable<LeaveRequestResponseDto>>(leaves);
        }

        public async Task<IEnumerable<LeaveRequestResponseDto>> GetWithFiltersAsync(LeaveFilterDto filter)
        {
            var leaves = await _leaveRepository.GetWithFiltersAsync(filter);
            return _mapper.Map<IEnumerable<LeaveRequestResponseDto>>(leaves);
        }

        #endregion

        #region Approvals
        public async Task<IEnumerable<LeaveRequestResponseDto>> GetCompanyRequestsAsync(Guid companyId, LeaveFilterDto? filter = null)
        {
            var requests = await _leaveRepository.GetCompanyRequestsAsync(companyId, filter);
            return _mapper.Map<IEnumerable<LeaveRequestResponseDto>>(requests);
        }

        public async Task<LeaveRequestResponseDto> ApproveAsync(Guid requestId, Guid approverId, LeaveApprovalDto dto)
        {
            var leave = await _leaveRepository.GetByIdAsync(requestId)
                        ?? throw new KeyNotFoundException("Leave request not found.");

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be approved.");

            var balance = await _leaveRepository.GetBalanceByEmployeeIdAsync(leave.EmployeeId)
                          ?? throw new InvalidOperationException("Leave balance not found.");

            var duration = (leave.EndDate.Date - leave.StartDate.Date).Days + 1;
            if (!HasEnoughBalance(balance, leave.LeaveType, duration))
                throw new InvalidOperationException("Not enough balance for this leave type.");

            DeductBalance(balance, leave.LeaveType, duration);
            await _leaveRepository.UpdateBalanceAsync(balance);

            leave.Status = LeaveStatus.Approved;
            leave.ApprovedById = approverId;
            leave.ApprovalDate = DateTime.UtcNow;

            await _leaveRepository.UpdateAsync(leave);
            return _mapper.Map<LeaveRequestResponseDto>(leave);
        }

        public async Task<LeaveRequestResponseDto> RejectAsync(Guid requestId, Guid approverId, LeaveRejectionDto dto)
        {
            var leave = await _leaveRepository.GetByIdAsync(requestId)
                        ?? throw new KeyNotFoundException("Leave request not found.");

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be rejected.");

            leave.Status = LeaveStatus.Rejected;
            leave.Reason = dto.RejectionReason;
            leave.ApprovedById = approverId;
            leave.ApprovalDate = DateTime.UtcNow;

            await _leaveRepository.UpdateAsync(leave);
            return _mapper.Map<LeaveRequestResponseDto>(leave);
        }

        #endregion

        #region Balance

        public async Task<LeaveBalanceDto> GetBalanceAsync(Guid employeeId)
        {
            var balance = await _leaveRepository.GetBalanceByEmployeeIdAsync(employeeId)
                          ?? throw new KeyNotFoundException("Leave balance not found.");

            // المابّر يحوّلها، أو نحسب المتبقيات هنا لو DTO يحتويها
            return _mapper.Map<LeaveBalanceDto>(balance);
        }

        public async Task<LeaveBalanceDto> UpdateBalanceAsync(Guid employeeId, LeaveBalanceUpdateDto dto)
        {
            var balance = await _leaveRepository.GetBalanceByEmployeeIdAsync(employeeId)
                          ?? throw new KeyNotFoundException("Leave balance not found.");

            balance.AnnualLeave = dto.AnnualLeave;
            balance.SickLeave = dto.SickLeave;
            balance.EmergencyLeave = dto.EmergencyLeave;
            balance.MaternityLeave = dto.MaternityLeave;
            balance.UnpaidLeave = dto.UnpaidLeave;
            balance.LastUpdated = DateTime.UtcNow;

            await _leaveRepository.UpdateBalanceAsync(balance);
            return _mapper.Map<LeaveBalanceDto>(balance);
        }


        public async Task<IEnumerable<LeaveBalanceDto>> GenerateBalancesAsync(Guid companyId)
        {
            var employees = await _userRepository.GetCompanyEmployees(companyId);

            var balances = new List<LeaveBalance>();

            foreach (var employee in employees)
            {
                var existing = await _leaveRepository.GetBalanceByEmployeeIdAsync(employee.Id);
                if (existing != null) continue; 

                var balance = new LeaveBalance
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = employee.Id,
                    AnnualLeave = 21, 
                    SickLeave = 14,
                    EmergencyLeave = 7,
                    MaternityLeave = (employee.Gender == "Female" ? 90 : 0),
                    UnpaidLeave = 0,
                    LastUpdated = DateTime.UtcNow
                };

                await _leaveRepository.AddBalanceAsync(balance);
                balances.Add(balance);
            }

            return _mapper.Map<IEnumerable<LeaveBalanceDto>>(balances);
        }

        #endregion

        #region Reports

        public async Task<LeaveReportDto> GetReportAsync(Guid employeeId, DateTime from, DateTime to)
        {
            var leaves = await _leaveRepository.GetRangeAsync(employeeId, from.Date, to.Date);

            var employeeName = leaves.FirstOrDefault()?.Employee?.UserName ?? string.Empty;

            var total = leaves.Count();
            var approved = leaves.Count(l => l.Status == LeaveStatus.Approved);
            var rejected = leaves.Count(l => l.Status == LeaveStatus.Rejected);
            var pending = leaves.Count(l => l.Status == LeaveStatus.Pending);
            var cancelled = leaves.Count(l => l.Status == LeaveStatus.Cancelled);

            int SumDays(Func<LeaveRequest, bool> predicate) =>
                leaves.Where(predicate).Sum(l => (l.EndDate.Date - l.StartDate.Date).Days + 1);

            var totalDays = SumDays(_ => true);
            var annualDays = SumDays(l => l.LeaveType == LeaveType.Annual);
            var sickDays = SumDays(l => l.LeaveType == LeaveType.Sick);
            var emergencyDays = SumDays(l => l.LeaveType == LeaveType.Emergency);
            var maternityDays = SumDays(l => l.LeaveType == LeaveType.Maternity);
            var unpaidDays = SumDays(l => l.LeaveType == LeaveType.Unpaid);

            return new LeaveReportDto
            {
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                TotalRequests = total,
                ApprovedRequests = approved,
                RejectedRequests = rejected,
                PendingRequests = pending,
                CancelledRequests = cancelled,
                TotalDaysTaken = totalDays,
                AnnualDays = annualDays,
                SickDays = sickDays,
                EmergencyDays = emergencyDays,
                MaternityDays = maternityDays,
                UnpaidDays = unpaidDays
            };
        }

        #endregion

        #region Helpers

        private static bool HasEnoughBalance(LeaveBalance b, LeaveType type, int days) => type switch
        {
            LeaveType.Annual => (b.AnnualLeave - b.UsedAnnualLeave) >= days,
            LeaveType.Sick => (b.SickLeave - b.UsedSickLeave) >= days,
            LeaveType.Emergency => (b.EmergencyLeave - b.UsedEmergencyLeave) >= days,
            LeaveType.Maternity => (b.MaternityLeave - b.UsedMaternityLeave) >= days,
            LeaveType.Unpaid => (b.UnpaidLeave - b.UsedUnpaidLeave) >= days,
            _ => false
        };

        private static void DeductBalance(LeaveBalance b, LeaveType type, int days)
        {
            switch (type)
            {
                case LeaveType.Annual: b.UsedAnnualLeave += days; break;
                case LeaveType.Sick: b.UsedSickLeave += days; break;
                case LeaveType.Emergency: b.UsedEmergencyLeave += days; break;
                case LeaveType.Maternity: b.UsedMaternityLeave += days; break;
                case LeaveType.Unpaid: b.UsedUnpaidLeave += days; break;
            }
            b.LastUpdated = DateTime.UtcNow;
        }

        #endregion
    }
}
