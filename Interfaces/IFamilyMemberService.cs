using Mawared.DTOs.Employee;

namespace Mawared.Interfaces
{
    public interface IFamilyMemberService
    {
        Task<IEnumerable<FamilyMemberDto>> GetByUserIdAsync(Guid userId);
        Task<FamilyMemberDto> GetByIdAsync(Guid id);
        Task<FamilyMemberDto> CreateAsync(FamilyMemberDto dto);
        Task<bool> UpdateAsync(Guid id, FamilyMemberDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
