using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDto> GetCompanyByIdAsync(Guid id);
        Task<List<CompanyDto>> GetAllCompanysAsync();
        Task<CompanyDto> CreateCompanyAsync(CompanyDto companyDto);
        Task<bool> UpdateCompanyAsync(Guid id, CompanyDto companyDto);
        Task<bool> DeleteCompanyAsync(Guid id);
    }

}
