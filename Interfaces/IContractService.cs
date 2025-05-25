using Mawared.DTOs.Employee.Contracts;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IContractService
    {
        Task<Guid> CreateContractAsync(ContractCreateDto dto);
        Task<ContractResponseDto?> GetContractByIdAsync(Guid id);
        Task<IEnumerable<ContractResponseDto>> GetAllContractsAsync(Guid userId);
        Task<bool> DeleteContractAsync(Guid id);
        Task<bool> UpdateContractAsync(Guid id, ContractUpdateDto dto, string changedBy);
        Task<IEnumerable<AuditLog>> GetContractAuditLogAsync(Guid contractId);
        Task<IEnumerable<AuditLog>> GetContractAuditLogsByUserIdAsync(Guid appUserId);
    }
}
