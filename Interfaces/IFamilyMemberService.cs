using Mawared.DTOs.Employee;

namespace Mawared.Interfaces
{
    public interface IFamilyMemberService
    {
        Task<IEnumerable<FamilyMemberDto>> GetByUserIdAsync(Guid userId);
        Task<FamilyMemberDto> GetByIdAsync(Guid id);
        Task<FamilyMemberDto?> CreateAsync(CreateFamilyMemberDto dto);
        Task<bool> UpdateAsync(Guid id, UpdateFamilyMemberDto dto);
        Task<bool> DeleteAsync(Guid id);
    }

}
