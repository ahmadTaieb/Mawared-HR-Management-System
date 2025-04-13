using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface IDocumentService
    {
        Task<IEnumerable<DocumentDto>> GetAllDocumentsAsync();
        Task<DocumentDto> GetDocumentByIdAsync(Guid id);
        Task<IEnumerable<DocumentDto>> GetDocumentsByCompanyAsync(Guid companyId);
        Task<DocumentDto> AddDocumentAsync(DocumentDto documentDto);
        Task<bool> UpdateDocumentAsync(Guid id, DocumentDto documentDto);
        Task<bool> DeleteDocumentAsync(Guid id);
    }

}
