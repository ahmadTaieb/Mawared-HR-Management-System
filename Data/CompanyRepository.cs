using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class CompanyRepository(DataContext context) : ICompanyRepository
    {
        private readonly DataContext _context = context;

        public async Task<Company?> GetCompanyByIdAsync(Guid id)
        {
            return await _context.Companies
                .Include(o => o.Admin) 
                .Include(o => o.Area)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Company>> GetAllCompanysAsync()
        {
            return await _context.Companies
                .Include(o => o.Admin)
                .Include(o => o.Area)
                .ToListAsync();
        }

        public async Task AddCompanyAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
        }

        public void UpdateCompany(Company company)
        {
            _context.Entry(company).State = EntityState.Modified;
        }

        public void DeleteCompany(Company company)
        {
            _context.Companies.Remove(company);
        }
    }
}
