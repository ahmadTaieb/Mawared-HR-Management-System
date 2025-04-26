using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDto> GetCompanyByIdAsync(Guid id);
        Task<List<CompanyDto>> GetAllCompanysAsync();
        Task<CompanyDto> CreateCompanyAsync(CompanyDto companyDto);
        Task<bool> DeleteCompanyAsync(Guid id);
        Task UploadLogoAsync(Guid companyId, IFormFile file);
        Task RemoveLogoAsync(Guid companyId);
        Task<bool> UpdateContactInformationAsync(Guid id, ContactInformationDto companyDto);
        Task<bool> UpdateGeneralInformationAsync(Guid id, GeneralInformationDto companyDto);
    }

}
