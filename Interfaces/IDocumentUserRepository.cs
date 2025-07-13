using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IDocumentUserRepository
    {
        Task AddAsync(DocumentUser doc);
        Task<DocumentUser?> GetByIdAsync(Guid id);
        Task<IEnumerable<DocumentUser>> GetByUserIdAsync(Guid userId);
        void Remove(DocumentUser doc);
    }
}
