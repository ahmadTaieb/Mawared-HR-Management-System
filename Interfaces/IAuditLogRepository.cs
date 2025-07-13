using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<IEnumerable<AuditLog>> GetByEntityIdAsync(string entityName, Guid entityId);
        Task AddAsync(AuditLog log);
        Task AddRangeAsync(IEnumerable<AuditLog> logs);
        Task<IEnumerable<AuditLog>> GetContractAuditLogsByUserIdAsync(Guid appUserId);

    }

}
