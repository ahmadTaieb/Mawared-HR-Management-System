using Mawared.DTOs;
using Mawared.DTOs.Employee;

namespace Mawared.Interfaces
{
    public interface IAppUserService
    {
        Task<Guid> CreateAsync(RegisterDto userDto, string creatorRole);
        Task<bool> UpdateBasicInfoAsync(Guid userId, UpdateBasicInformationDto dto);
        Task<bool> UpdateIdIqamaInfoAsync(Guid userId, UpdateIdIqamaDto dto);
        Task<bool> UpdateAddressInSaudiAsync(Guid userId, UpdateAddressInSaudiDto dto);
        Task<bool> UpdateEmergencyContactAsync(Guid userId, UpdateEmergencyContactDto dto);
        Task<bool> DeleteUserAsync(Guid userId);
        Task<IEnumerable<AppUserResponseDto>> GetUsersByCompanyAsync(Guid companyId);
        Task<AppUserResponseDto> GetUserById(Guid userId);
        Task<bool> UpdatePassportAsync(Guid userId, UpdatePassportDto dto);
    }
}
