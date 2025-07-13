using Mawared.DTOs.DocumentUser;

namespace Mawared.Interfaces
{
    public interface IDocumentUserService
    {
        Task<Guid> CreateAsync(DocumentUserCreateDto dto);
        Task UpdateAsync(Guid id, DocumentUserUpdateDto dto);
        Task<IEnumerable<DocumentUserDto>> GetByUserIdAsync(Guid userId);
        Task<DocumentUserDto> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
