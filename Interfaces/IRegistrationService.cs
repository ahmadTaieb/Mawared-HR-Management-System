using Mawared.DTOs.Registration;

namespace Mawared.Interfaces
{
    public interface IRegistrationService
    {
        Task<IEnumerable<RegistrationDetailsDto>> GetAllRegistrationsAsync();
        Task<RegistrationDetailsDto?> GetRegistrationByIdAsync(Guid id);
        Task<IEnumerable<RegistrationDetailsDto>> GetRegistrationsByCompanyIdAsync(Guid companyId);
        Task<Guid> CreateRegistrationAsync(RegistrationCreateDto registrationDto);
        Task<bool> UpdateRegistrationAsync(RegistrationUpdateDto registrationDto);
        Task<bool> DeleteRegistrationAsync(Guid id);
    }

}
