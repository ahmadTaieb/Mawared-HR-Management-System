using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IPreviousRecordRepository
    {
        Task AddAsync(PreviousRecord previousRecord);
        Task<IEnumerable<PreviousRecord>> GetAllByUserId (Guid guid);
    }
}
