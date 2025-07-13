using Mawared.DTOs.Employee;

namespace Mawared.Interfaces
{
    public interface IEducationService
    {
        Task<IEnumerable<EducationDto>> GetByUserIdAsync(Guid userId);
        Task<EducationDto> GetByIdAsync(Guid id);
        Task<EducationDto> CreateAsync(EducationCreateDto dto);
        Task<bool> UpdateAsync(Guid id, EducationUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
