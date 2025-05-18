using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllAsync();
        Task<Document> GetByIdAsync(Guid id);
        Task<IEnumerable<Document>> GetByCompanyAsync(Guid companyId);
        Task AddAsync(Document document);
        void Update(Document document);
        void Delete(Document document);
    }

}
