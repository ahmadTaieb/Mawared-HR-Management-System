using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IDocumentTypeRepository
    {
        Task<IEnumerable<DocumentType>> GetAllAsync();
        Task AddAsync(DocumentType documentType);
    }
}
