using Mawared.DTOs.Transaction;

namespace Mawared.Interfaces
{
    public interface ITransactionService
    {
        Task<TransactionDto> CreateAsync(TransactionCreateDto dto);
        Task<bool> UpdateAsync(TransactionUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<TransactionDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<TransactionDto>> GetAllByUserAsync(Guid userId);
    }

}
