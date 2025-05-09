using Mawared.DTOs.Document;

namespace Mawared.Interfaces
{
    
    public interface IDocumentService
    {
        Task<IEnumerable<DocumentDto>> GetAllDocumentsAsync();
        Task<DocumentDto> GetDocumentByIdAsync(Guid id);
        Task<IEnumerable<DocumentDto>> GetDocumentsByCompanyAsync(Guid companyId);
        Task<DocumentDto> UploadDocumentAsync(DocumentDto dto);
        Task<bool> UpdateDocumentAsync(Guid id, DocumentUpdateDto dto);
        Task<bool> DeleteDocumentAsync(Guid id);
    }
   

}
