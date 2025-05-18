using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ICompanyRepository
    {
        Task<Company?> GetCompanyByIdAsync(Guid id);
        Task<List<Company>> GetAllCompanysAsync();
        Task AddCompanyAsync(Company company);
        void UpdateCompany(Company company);
        void DeleteCompany(Company company);
    }

}
