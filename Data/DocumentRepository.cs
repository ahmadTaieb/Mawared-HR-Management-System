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

    public async Task<IEnumerable<Document>> GetAllDocumentsAsync()
    {
        return await _context.Documents.ToListAsync();
    }

    public async Task<Document> GetDocumentByIdAsync(Guid id)
    {
        return await _context.Documents.FindAsync(id);
    }

    public async Task<IEnumerable<Document>> GetDocumentsByCompanyAsync(Guid companyId)
    {
        return await _context.Documents.Where(d => d.CompanyId == companyId).ToListAsync();
    }

    public async Task AddDocumentAsync(Document document)
    {
        await _context.Documents.AddAsync(document);
    }

    public void UpdateDocument(Document document)
    {
        _context.Entry(document).State = EntityState.Modified;
    }

    public void DeleteDocument(Document document)
    {
        _context.Documents.Remove(document);
    }

    
}

}
