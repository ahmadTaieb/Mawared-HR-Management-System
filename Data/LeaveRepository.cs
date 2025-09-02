namespace Mawared.Data
{

    using Microsoft.EntityFrameworkCore;
    using global::Mawared.DTOs.Leaves;
    using global::Mawared.Entities;
    using global::Mawared.Interfaces;
    using Azure.Core;

    namespace Mawared.Repositories
    {
        public class LeaveRepository : ILeaveRepository
        {
            private readonly DataContext _context;
            private readonly ILogger<LeaveRepository> _logger;

            public LeaveRepository(DataContext context, ILogger<LeaveRepository> logger)
            {
                _context = context;
                _logger = logger;
            }

            #region Leave Requests

            public async Task<LeaveRequest?> GetByIdAsync(Guid id)
            {
                return await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Include(l => l.ApprovedBy)
                    .FirstOrDefaultAsync(l => l.Id == id);
            }

            public async Task<IEnumerable<LeaveRequest>> GetAllAsync()
            {
                return await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Include(l => l.ApprovedBy)
                    .OrderByDescending(l => l.RequestDate)
                    .ToListAsync();
            }

            public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId)
            {
                return await _context.LeaveRequests
                    .Where(l => l.EmployeeId == employeeId)
                    .Include(l => l.ApprovedBy)
                    .OrderByDescending(l => l.RequestDate)
                    .ToListAsync();
            }

            public async Task<IEnumerable<LeaveRequest>> GetWithFiltersAsync(LeaveFilterDto filter)
            {
                var query = _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Include(l => l.ApprovedBy)
                    .AsQueryable();

                if (filter.EmployeeId.HasValue)
                    query = query.Where(l => l.EmployeeId == filter.EmployeeId);

                if (filter.Status.HasValue)
                    query = query.Where(l => l.Status == filter.Status);

                if (filter.FromDate.HasValue)
                    query = query.Where(l => l.StartDate >= filter.FromDate);

                if (filter.ToDate.HasValue)
                    query = query.Where(l => l.EndDate <= filter.ToDate);

                return await query.OrderByDescending(l => l.RequestDate).ToListAsync();
            }

            public async Task AddAsync(LeaveRequest request)
            {
                await _context.LeaveRequests.AddAsync(request);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(LeaveRequest request)
            {
                _context.LeaveRequests.Update(request);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(Guid id)
            {
                var leave = await GetByIdAsync(id);
                if (leave != null)
                {
                    _context.LeaveRequests.Remove(leave);
                    await _context.SaveChangesAsync();
                }
            }
            public async Task<IEnumerable<LeaveRequest>> GetCompanyRequestsAsync(Guid companyId, LeaveFilterDto? filter = null)
            {
                var query = _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Where(l => l.Employee.CompanyId == companyId)
                    .AsQueryable();

                if (filter != null)
                {
                    if (filter.Status.HasValue)
                        query = query.Where(l => l.Status == filter.Status.Value);

                    if (filter.FromDate.HasValue)
                        query = query.Where(l => l.StartDate >= filter.FromDate.Value);

                    if (filter.ToDate.HasValue)
                        query = query.Where(l => l.EndDate <= filter.ToDate.Value);
                }

                return await query
                    .OrderByDescending(l => l.RequestDate)
                    .ToListAsync();
            }

            #endregion

            #region Leave Balance

            public async Task AddBalanceAsync(LeaveBalance balance)
            {
                await _context.LeaveBalances.AddAsync(balance);
                await _context.SaveChangesAsync();
            }
            public async Task<LeaveBalance?> GetBalanceByEmployeeIdAsync(Guid employeeId)
            {
                return await _context.LeaveBalances
                    .Include(b => b.Employee)
                    .FirstOrDefaultAsync(b => b.EmployeeId == employeeId);
            }

            public async Task UpdateBalanceAsync(LeaveBalance balance)
            {
                _context.LeaveBalances.Update(balance);
                await _context.SaveChangesAsync();
            }

            #endregion

            #region Reports

            public async Task<IEnumerable<LeaveRequest>> GetRangeAsync(Guid employeeId, DateTime from, DateTime to)
            {
                return await _context.LeaveRequests
                    .Where(l => l.EmployeeId == employeeId &&
                                l.StartDate >= from &&
                                l.EndDate <= to)
                    .Include(l => l.ApprovedBy)
                    .ToListAsync();
            }

            #endregion
        }
    }

}
