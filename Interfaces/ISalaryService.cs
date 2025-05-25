using Mawared.DTOs.Salary;

namespace Mawared.Interfaces
{
    public interface ISalaryService
    {
        Task<SalaryDto> CreateAsync(SalaryCreateDto dto);
        Task<SalaryDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<SalaryDto>> GetByUserIdAsync(Guid userId);
        Task<Guid> UpdateAsync(Guid salaryId, SalaryUpdateDto dto);

    }

}
