using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class LocationRepository : ILocationRepository
    {
        private readonly DataContext _context;

        public LocationRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<Location?> GetByIdAsync(Guid id)
        {
            return await _context.Locations
                .Include(l => l.Parent)
                .Include(l => l.Manager)
                .Include(l => l.SubLocations)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Location>> GetByCompanyAsync(Guid companyId)
        {
            return await _context.Locations
                .Where(l => l.CompanyId == companyId)
                .Include(l => l.SubLocations)
                .Include(l => l.Manager)
                .ToListAsync();
        }

        public async Task<Guid> AddAsync(Location location)
        {
            await _context.Locations.AddAsync(location);
            return location.Id;
        }

        public async Task UpdateAsync(Location location)
        {
            _context.Entry(location).State = EntityState.Modified;
        }

        public async Task RemoveAsync(Location location)
        {
            _context.Locations.Remove(location);
        }
    }
}

