using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction entity);
        Task RemoveAsync(Transaction entity);
        Task<Transaction?> GetByIdAsync(Guid id);
        Task<IEnumerable<Transaction>> GetAllByUserAsync(Guid userId);
        Task UpdateAsync(Transaction entity);
    }

}
