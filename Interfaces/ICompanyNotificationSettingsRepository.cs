using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ICompanyNotificationSettingsRepository
    {
        Task<CompanyNotificationSettings> GetByCompanyIdAsync(Guid companyId);
        Task CreateAsync(CompanyNotificationSettings companyNotificationSettings);
        Task UpdateAsync(CompanyNotificationSettings settings);
    }

}
