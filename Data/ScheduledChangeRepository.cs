using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class ScheduledChangeRepository : IScheduledChangeRepository
    {
        private readonly DataContext _context;
        public async Task AddAsync(ScheduledChange scheduledChange)
        {
            await _context.ScheduledChanges.AddAsync(scheduledChange);
        }

        public async Task<IEnumerable<ScheduledChange>> GetAllByUserId(Guid guid)
        {
            return await _context.ScheduledChanges
                .Where(x => x.AppUserId == guid)
                .ToListAsync();
        }
    }
}
