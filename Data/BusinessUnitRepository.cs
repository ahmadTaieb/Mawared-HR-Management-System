using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{

    public class BusinessUnitRepository : IBusinessUnitRepository
    {
        private readonly DataContext _context;

        public BusinessUnitRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BusinessUnit>> GetAllAsync()
        {
            return await _context.BusinessUnits
                .Include(b => b.Manager)
                .ToListAsync();
        }

        public async Task<BusinessUnit> GetByIdAsync(Guid id)
        {
            var businessUnit = await _context.BusinessUnits
                .Include(b => b.Manager)
                .FirstOrDefaultAsync(b => b.Id == id);

            return businessUnit;
        }

        public async Task AddBusinessUnitAsync(BusinessUnit businessUnit)
        {
            await _context.BusinessUnits.AddAsync(businessUnit);
        }

        public void Remove(BusinessUnit businessUnit)
        {
            _context.BusinessUnits.Remove(businessUnit);
        }

        public void UpdateBusinessUnit(BusinessUnit businessUnit)
        {
            _context.Entry(businessUnit).State = EntityState.Modified;
        }

    }



}
