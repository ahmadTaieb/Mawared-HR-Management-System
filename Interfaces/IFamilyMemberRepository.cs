using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IFamilyMemberRepository
    {
        Task<IEnumerable<FamilyMember>> GetByUserIdAsync(Guid userId);
        Task<FamilyMember> GetByIdAsync(Guid id);
        Task AddAsync(FamilyMember member);
        Task UpdateAsync(FamilyMember member);
        Task DeleteAsync(FamilyMember member);
    }
}
