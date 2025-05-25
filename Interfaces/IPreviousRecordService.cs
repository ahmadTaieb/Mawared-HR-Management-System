using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IPreviousRecordService
    {
        Task AddAsync(PreviousRecord previousRecord);
        Task<IEnumerable<PreviousRecord>> GetAllByUserIdAsync (Guid id);
    }
}
