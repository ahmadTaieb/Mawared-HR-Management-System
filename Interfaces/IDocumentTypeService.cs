using Mawared.DTOs.DocumentType;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IDocumentTypeService
    {
        Task<IEnumerable<DocumentType>> GetAllAsync();
        Task<Guid> CreateAsync(DocumentTypeCreateDto dto);
    }

}
