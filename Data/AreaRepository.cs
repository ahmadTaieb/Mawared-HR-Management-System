using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace Mawared.Data
{
    public class AreaRepository : IAreaRepository
    {
        private readonly DataContext _context;
        public AreaRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<Guid> CreateArea(Area area)
        {
            _context.Areas.Add(area);
            return area.Id;
        }

        public async Task<Guid?> CheckAreaIfExists(string country, string region, string city, string? addressAr, string? addressEn)
        {
            var area = _context.Areas.FirstOrDefault(x => x.Country == country && x.City == city && x.Region == region && x.AddressEn == addressEn && x.AddressAr == addressAr);
            return area?.Id;
        }

        public async Task<Area?> GetAreaByIdAsync(Guid id)
        {
            var area = await _context.Areas.FirstOrDefaultAsync(x => x.Id == id);
            return area;
        }
    }
}
