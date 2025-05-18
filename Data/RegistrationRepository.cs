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
            return await _context.Registrations
                .IgnoreAutoIncludes()
                .ToListAsync();
        }

        public async Task<Registration?> GetByIdAsync(Guid id)
        {
            return await _context.Registrations
                .Include(x => x.ParentRegistration)
                .IgnoreAutoIncludes()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Registration>> GetByCompanyIdAsync(Guid companyId)
        {
            return await _context.Registrations
                .Where(r => r.CompanyId == companyId)
                .IgnoreAutoIncludes()
                .IgnoreQueryFilters()
                .Include(x => x.ParentRegistration)
                .ToListAsync();
        }

        public async Task<Guid> AddAsync(Registration registration)
        {
            var x = await _context.Registrations.AddAsync(registration);
           return x.Entity.Id;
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
