using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class FamilyMemberRepository : IFamilyMemberRepository
    {
        private readonly DataContext _context;

        public FamilyMemberRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FamilyMember>> GetByUserIdAsync(Guid userId)
        {
            return await _context.FamilyMembers
                .Where(f => f.AppUserId == userId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<FamilyMember?> GetByIdAsync(Guid id)
        {
            return await _context.FamilyMembers
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddAsync(FamilyMember member)
        {
            await _context.FamilyMembers.AddAsync(member);
        }

        public async Task UpdateAsync(FamilyMember member)
        {
            _context.FamilyMembers.Update(member);
        }

        public async Task DeleteAsync(FamilyMember member)
        {
            _context.FamilyMembers.Remove(member);
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.FamilyMembers
                .AnyAsync(f => f.Id == id);
        }
    }
}
