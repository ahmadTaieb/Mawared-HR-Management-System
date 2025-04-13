using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Mawared.Data
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DataContext _context;

        public DepartmentRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync(Guid companyId)
        {
            return await _context.Departments
                .Where(d => d.CompanyId == companyId)
                .Include(d => d.Manager)
                .Include(d => d.ParentDepartment)
                .Include(d => d.SubDepartments)
                .ToListAsync();
        }

        public async Task<Department> GetByIdAsync(Guid id)
        {
            return await _context.Departments
                .Include(d => d.Company)
                .Include(d => d.Manager)
                .Include(d => d.ParentDepartment)
                .Include(d => d.SubDepartments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<Department?> GetByIdWithSubDepartmentsAsync(Guid id)
        {
            return await _context.Departments
                .Include(d => d.SubDepartments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Department department)
        {
            await _context.Departments.AddAsync(department);

        }

        public async Task UpdateAsync(Department department)
        {

            _context.Entry(department).State = EntityState.Modified;

        }

        public async Task DeleteAsync(Department department)
        {
            _context.Departments.Remove(department);
        }
    }

}
