using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class PreviousRecordrepository : IPreviousRecordRepository
    {
        private readonly DataContext _context;
        public PreviousRecordrepository (DataContext context)
        {
            _context = context;
        }
        public async Task AddAsync(PreviousRecord previousRecord)
        {
            await _context.PreviousRecords.AddAsync(previousRecord);    
        }

        public async Task<IEnumerable<PreviousRecord>> GetAllByUserId(Guid guid)
        {
            return await  _context.PreviousRecords.
                Where( x => x.AppUserId == guid).
                ToListAsync();
            
        }
    }
}
