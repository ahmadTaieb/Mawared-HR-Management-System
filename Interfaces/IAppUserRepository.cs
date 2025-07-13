using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IAppUserRepository
    {
        Task<AppUser?> GetByIdAsync(Guid id);
        Task<AppUser?> GetByEmailAsync(string email);
        Task AddAsync(AppUser user);
        Task UpdateAsync(AppUser user);
        Task DeleteAsync(AppUser user);
        Task<string?> UpdateUserFileAsync(Guid userId, string fileUrl, string propertyName);
        Task<bool> UserExistsAsync(Guid id);
    }
}
