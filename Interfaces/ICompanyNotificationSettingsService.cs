using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface ICompanyNotificationSettingsService
    {
        Task<CompanyNotificationSettingsDto> GetSettingsAsync(Guid companyId);
        Task UpdateSettingsAsync(Guid companyId, CompanyNotificationSettingsDto settingsDto);
    }
}
