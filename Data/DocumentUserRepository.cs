using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class DocumentUserRepository : IDocumentUserRepository
    {
        private readonly DataContext _context;
        public DocumentUserRepository(DataContext context) => _context = context;

        public async Task AddAsync(DocumentUser doc) => await _context.DocumentUsers.AddAsync(doc);

        public async Task<DocumentUser?> GetByIdAsync(Guid id) =>
            await _context.DocumentUsers.Include(x => x.DocumentType).FirstOrDefaultAsync(x => x.Id == id);

        public async Task<IEnumerable<DocumentUser>> GetByUserIdAsync(Guid userId) =>
            await _context.DocumentUsers.Where(x => x.AppUserId == userId).ToListAsync();

        public void Remove(DocumentUser doc) => _context.DocumentUsers.Remove(doc);
    }
}
