using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllDocumentsAsync();
        Task<Document> GetDocumentByIdAsync(Guid id);
        Task<IEnumerable<Document>> GetDocumentsByCompanyAsync(Guid companyId);
        Task AddDocumentAsync(Document document);
        void UpdateDocument(Document document);
        void DeleteDocument(Document document);
        
    }

}
