using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IScheduledChangeService
    {
        Task AddAsync(ScheduledChange scheduledChange);
        Task<IEnumerable<ScheduledChange>> GetAllByUserIdAsync(Guid id);
    }
}
