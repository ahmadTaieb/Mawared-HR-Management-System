using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IContractRepository
    {
        Task<Contract?> GetByIdAsync(Guid id);
        Task<IEnumerable<Contract>> GetAllAsync(Guid userId);
        Task AddAsync(Contract contract);
        Task Remove(Contract contract);
    }

}
