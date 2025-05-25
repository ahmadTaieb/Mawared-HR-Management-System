using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IScheduledChangeRepository
    {
        Task AddAsync(ScheduledChange scheduledChange);
        Task<IEnumerable<ScheduledChange>> GetAllByUserId(Guid guid);
    }
}
