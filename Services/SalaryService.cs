using Mawared.Data;
using Mawared.DTOs.Salary;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Services
{
    public class SalaryService : ISalaryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly DataContext _context;

        public SalaryService(IUnitOfWork unitOfWork,DataContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<SalaryDto> CreateAsync(SalaryCreateDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(dto.AppUserId);
            if (user == null)
            {
                throw new KeyNotFoundException("user not found");
            }
            var salary = new Salary
            {
                AppUserId = dto.AppUserId,
                PayrollAdministrator = dto.PayrollAdministrator,
                Components = dto.Components.Select(c => new SalaryComponent
                {
                    Name = c.Name,
                    Amount = c.Amount
                }).ToList()
            };

            await _unitOfWork.SalaryRepository.AddAsync(salary);
            await _unitOfWork.Complete();

            return new SalaryDto
            {
                Id = salary.Id,
                AppUserId = salary.AppUserId,
                PayrollAdministrator = salary.PayrollAdministrator,
                CreatedAt = salary.CreatedAt,
                Components = salary.Components.Select(c => new SalaryComponentDto
                {
                    Name = c.Name,
                    Amount = c.Amount
                }).ToList(),
                TotalAmount = salary.TotalAmount
            };
        }

        public async Task<SalaryDto?> GetByIdAsync(Guid id)
        {
            var s = await _unitOfWork.SalaryRepository.GetWithComponentsByIdAsync(id);
            if (s == null) return null;

            return new SalaryDto
            {
                Id = s.Id,
                AppUserId = s.AppUserId,
                PayrollAdministrator = s.PayrollAdministrator,
                CreatedAt = s.CreatedAt,
                Components = s.Components.Select(c => new SalaryComponentDto
                {
                    Name = c.Name,
                    Amount = c.Amount
                }).ToList(),
                TotalAmount = s.TotalAmount
            };
        }

        public async Task<IEnumerable<SalaryDto>> GetByUserIdAsync(Guid userId)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("user not found");
            }
            var salaries = await _unitOfWork.SalaryRepository.GetByUserIdAsync(userId);
            return salaries.Select(s => new SalaryDto
            {
                Id = s.Id,
                AppUserId = s.AppUserId,
                PayrollAdministrator = s.PayrollAdministrator,
                CreatedAt = s.CreatedAt,
                Components = s.Components.Select(c => new SalaryComponentDto
                {
                    Name = c.Name,
                    Amount = c.Amount
                }).ToList(),
                TotalAmount = s.TotalAmount
            });
        }
        public async Task<Guid> UpdateAsync(Guid salaryId, SalaryUpdateDto dto)
        {
            var exists = await _unitOfWork.SalaryRepository.ExistsAsync(salaryId);
            if (!exists)
                throw new KeyNotFoundException("Salary not found");

            var salary = await _context.Salaries
                .AsNoTracking()
                .Include(s => s.Components)
                .FirstOrDefaultAsync(s => s.Id == salaryId);

            if (salary == null)
                throw new KeyNotFoundException("Salary not found");

            var oldComponents = await _context.SalaryComponents
                .Where(c => c.SalaryId == salaryId)
                .ToListAsync();
            _context.SalaryComponents.RemoveRange(oldComponents);

            var updatedSalary = new Salary
            {
                Id = salary.Id,
                AppUserId = salary.AppUserId,
                PayrollAdministrator = string.IsNullOrWhiteSpace(dto.PayrollAdministrator)
                    ? salary.PayrollAdministrator
                    : dto.PayrollAdministrator,
                CreatedAt = salary.CreatedAt,
                TotalAmount = dto.Components.Sum(c => c.Amount),
                Components = dto.Components.Select(c => new SalaryComponent
                {
                    Id = Guid.NewGuid(),
                    SalaryId = salary.Id,
                    Name = c.Name,
                    Amount = c.Amount
                }).ToList()
            };

            _context.Salaries.Attach(updatedSalary);
            _context.Entry(updatedSalary).State = EntityState.Modified;

            foreach (var component in updatedSalary.Components)
            {
                _context.Entry(component).State = EntityState.Added;
            }

            var result = await _context.SaveChangesAsync();
            if (result <= 0)
                throw new InvalidOperationException("Failed to update salary.");

            return salary.Id;
        }






    }
}
