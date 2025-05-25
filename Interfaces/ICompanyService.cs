using Mawared.DTOs;
using Mawared.DTOs.Company;

namespace Mawared.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyResponseDto> GetCompanyByIdAsync(Guid id);
        Task<List<CompanyResponseDto>> GetAllCompanysAsync();
        Task<CompanyResponseDto> CreateCompanyAsync(CompanyDto companyDto);
        Task<bool> DeleteCompanyAsync(Guid id);
        Task<bool> UploadLogoAsync(Guid companyId, IFormFile file);
        Task<bool> RemoveLogoAsync(Guid companyId);
        Task<bool> UpdateContactInformationAsync(Guid id, ContactInformationDto companyDto);
        Task<bool> UpdateGeneralInformationAsync(Guid id, GeneralInformationDto companyDto);
        Task<Guid> CreateCompanyWithAdminAsync(CompanyDto companyDto, string adminEmail);
    }

}
