using Mawared.DTOs;
using Mawared.DTOs.Employee;
using Mawared.Entities;
using Mawared.Helpers;

namespace Mawared.Interfaces;

public interface IUserRepository
{
    void Update(AppUser user);
    Task<IEnumerable<AppUser>> GetUsersAsync();
    Task<AppUser?> GetUserByIdAsync(Guid? id);
    Task<AppUser?> GetUserByUsernameAsync(string username);
    Task<PagedList<MemberDto>> GetMembersAsync(UserParams userParams);
    Task<AppUserResponseDto?> GetMemberAsync(string username, bool isCurrentUser);
    Task DeleteAsync(AppUser user);
    Task<AppUser> GetByIdAsync(Guid id);
    Task<AppUser> GetByEmailAsync(string email);
    Task AddAsync(AppUser user);
    Task UpdateAsync(AppUser user);
    Task<bool> UserExistsAsync(string email);
    Task<IEnumerable<AppUser>> GetCompanyEmployees(Guid companyId);
    


}
