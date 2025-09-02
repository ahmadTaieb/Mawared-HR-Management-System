using Mawared.DTOs.Leaves;

namespace Mawared.Interfaces
{
    public interface ILeaveService
    {
        Task<LeaveRequestResponseDto> CreateAsync(Guid employeeId, LeaveRequestCreateDto dto);
        Task<LeaveRequestResponseDto> UpdateAsync(Guid requestId, LeaveRequestUpdateDto dto);
        Task<bool> CancelAsync(Guid requestId);

        Task<LeaveRequestResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<LeaveRequestResponseDto>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<LeaveRequestResponseDto>> GetWithFiltersAsync(LeaveFilterDto filter);

        Task<LeaveRequestResponseDto> ApproveAsync(Guid requestId, Guid approverId, LeaveApprovalDto dto);
        Task<LeaveRequestResponseDto> RejectAsync(Guid requestId, Guid approverId, LeaveRejectionDto dto);

        Task<LeaveBalanceDto> GetBalanceAsync(Guid employeeId);
        Task<LeaveBalanceDto> UpdateBalanceAsync(Guid employeeId, LeaveBalanceUpdateDto dto);

        Task<LeaveReportDto> GetReportAsync(Guid employeeId, DateTime from, DateTime to);
        Task<IEnumerable<LeaveRequestResponseDto>> GetCompanyRequestsAsync(Guid companyId, LeaveFilterDto? filter = null);
        Task<IEnumerable<LeaveBalanceDto>> GenerateBalancesAsync(Guid companyId);


    }
}
