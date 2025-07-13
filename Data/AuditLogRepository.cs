using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Mawared.Data
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly DataContext _context;

        public AuditLogRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AuditLog>> GetByEntityIdAsync(string entityName, Guid entityId)
        {
            return await _context.AuditLogs
                .Where(a => a.EntityName == entityName && a.EntityId == entityId)
                .OrderByDescending(a => a.ChangedAt)
                .ToListAsync();
        }

        public async Task AddAsync(AuditLog log)
        {
            await _context.AuditLogs.AddAsync(log);
        }

        public async Task AddRangeAsync(IEnumerable<AuditLog> logs)
        {
            await _context.AuditLogs.AddRangeAsync(logs);
        }
        public async Task<IEnumerable<AuditLog>> GetContractAuditLogsByUserIdAsync(Guid appUserId)
        {
            return await (from audit in _context.AuditLogs
                          join contract in _context.Contracts
                          on audit.EntityId equals contract.Id
                          where audit.EntityName == nameof(Contract)
                                && contract.AppUserId == appUserId
                          orderby audit.ChangedAt descending
                          select audit).ToListAsync();
        }

    }

}
