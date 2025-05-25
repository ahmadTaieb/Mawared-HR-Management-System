using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Mawared.Data
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly DataContext _context;

        public SalaryRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Salary>> GetAllWithComponentsAsync()
        {
            return await _context.Salaries
                .Include(s => s.Components)
                .Include(s => s.AppUser)
                .ToListAsync();
        }

        public async Task<Salary?> GetWithComponentsByIdAsync(Guid id)
        {
            return await _context.Salaries
                .Include(s => s.Components)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Salary>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Salaries
                .Where(s => s.AppUserId == userId)
                .Include(s => s.Components)
                .ToListAsync();
        }
        public async Task<Salary?> GetByIdNoTrackingAsync(Guid id)
        {
            return await _context.Salaries
                       .AsNoTracking()
                       .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Salary?> GetByIdAsync(Guid id)
        {
            return await _context.Salaries.FindAsync(id);
        }

        public async Task<IEnumerable<Salary>> GetAllAsync()
        {
            return await _context.Salaries.ToListAsync();
        }

        public async Task AddAsync(Salary salary)
        {
            await _context.Salaries.AddAsync(salary);
        }

        public async Task Update(Salary salary)
        {
            _context.Salaries.Update(salary);
        }

        public void Remove(Salary salary)
        {
            _context.Salaries.Remove(salary);
        }
        public async Task DeleteComponentsBySalaryId(Guid salaryId)
        {
            var oldComponents = _context.SalaryComponents
        .Where(c => c.SalaryId == salaryId);

            _context.SalaryComponents.RemoveRange(oldComponents);
        }
        public async Task Attach(Salary salary)
        {
            _context.Salaries.Attach(salary);
        }

        public async Task MarkAsModified(Salary salary)
        {
            _context.Entry(salary).State = EntityState.Modified;

            foreach (var component in salary.Components)
            {
                _context.Entry(component).State = EntityState.Added;
            }
        }


        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Salaries.AnyAsync(s => s.Id == id);
        }



    }
}
