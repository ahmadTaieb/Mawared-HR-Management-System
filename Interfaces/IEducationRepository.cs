using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IEducationRepository
    {
        Task<IEnumerable<Education>> GetByUserIdAsync(Guid userId);
        Task<Education> GetByIdAsync(Guid id);
        Task AddAsync(Education education);
        Task UpdateAsync(Education education);
        Task DeleteAsync(Education education);
        Task<bool> ExistsAsync(Guid id);
    }
}
