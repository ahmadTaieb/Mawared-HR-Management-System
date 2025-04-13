using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface IRegistrationService
    {
        Task<IEnumerable<RegistrationDto>> GetAllRegistrationsAsync();
        Task<RegistrationDto?> GetRegistrationByIdAsync(Guid id);
        Task<IEnumerable<RegistrationDto>> GetRegistrationsByCompanyIdAsync(Guid companyId);
        Task<bool> CreateRegistrationAsync(RegistrationDto registrationDto);
        Task<bool> UpdateRegistrationAsync(Guid id, RegistrationDto registrationDto);
        Task<bool> DeleteRegistrationAsync(Guid id);
    }

}
