using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class EducationRepository : IEducationRepository
    {
        private readonly DataContext _context;

        public EducationRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Education>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Educations
                .Where(e => e.AppUserId == userId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Education?> GetByIdAsync(Guid id)
        {
            return await _context.Educations
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Education education)
        {
            await _context.Educations.AddAsync(education);
        }

        public async Task UpdateAsync(Education education)
        {
            _context.Educations.Update(education);
        }

        public async Task DeleteAsync(Education education)
        {
            _context.Educations.Remove(education);
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Educations
                .AnyAsync(e => e.Id == id);
        }
    }
}
