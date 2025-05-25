using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly DataContext _context;
        public DocumentTypeRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DocumentType>> GetAllAsync()
        {
            return await _context.DocumentTypes.ToListAsync();
        }

        public async Task AddAsync(DocumentType documentType)
        {
            await _context.DocumentTypes.AddAsync(documentType);
        }
    }

}
