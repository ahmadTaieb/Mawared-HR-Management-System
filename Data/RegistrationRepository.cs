using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly DataContext _context;

        public RegistrationRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Registration>> GetAllAsync()
        {
            return await _context.Registrations.Include(r => r.Company).ToListAsync();
        }

        public async Task<Registration?> GetByIdAsync(Guid id)
        {
            return await _context.Registrations.Include(r => r.Company).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Registration>> GetByCompanyIdAsync(Guid companyId)
        {
            return await _context.Registrations.Where(r => r.CompanyId == companyId).Include(r => r.Company).ToListAsync();
        }

        public async Task AddAsync(Registration registration)
        {
            await _context.Registrations.AddAsync(registration);
        }

        public async Task Update(Registration registration)
        {
             _context.Entry(registration).State = EntityState.Modified;
        }

        public async Task Remove(Registration registration)
        {

            _context.Registrations.Remove(registration);
        }
    }

}
