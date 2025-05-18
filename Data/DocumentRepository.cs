using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly DataContext _context;
        public DocumentRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _context.Documents.Include(x =>x.Company).ToListAsync();
        }

        public async Task<Document?> GetByIdAsync(Guid id)
        {
            return await _context.Documents
                .Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Document>> GetByCompanyAsync(Guid companyId)
        {
            return await _context.Documents.Where(d => d.CompanyId == companyId).Include(x => x.Company).ToListAsync();
        }

        public async Task AddAsync(Document document)
        {
            await _context.Documents.AddAsync(document);
        }

        public void Update(Document document)
        {
            _context.Entry(document).State = EntityState.Modified;
        }

        public void Delete(Document document)
        {
            _context.Documents.Remove(document);
        }
    }

}
