using Mawared.DTOs.Leaves;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ILeaveRepository
    {
        Task<LeaveRequest?> GetByIdAsync(Guid id);
        Task<IEnumerable<LeaveRequest>> GetAllAsync();
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId);
        Task<IEnumerable<LeaveRequest>> GetWithFiltersAsync(LeaveFilterDto filter);

        Task AddAsync(LeaveRequest request);
        Task UpdateAsync(LeaveRequest request);
        Task DeleteAsync(Guid id);

        Task<LeaveBalance?> GetBalanceByEmployeeIdAsync(Guid employeeId);
        Task UpdateBalanceAsync(LeaveBalance balance);

        Task<IEnumerable<LeaveRequest>> GetRangeAsync(Guid employeeId, DateTime from, DateTime to);
    }
}
