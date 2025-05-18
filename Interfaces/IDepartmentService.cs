using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(Guid companyId);
        Task<DepartmentDto> GetDepartmentByIdAsync(Guid id);
        Task<Guid> CreateDepartmentAsync(DepartmentCreateDto departmentDto);
        Task<bool> UpdateDepartmentAsync(Guid id, DepartmentUpdateDto departmentDto);
        Task<bool> DeleteDepartmentAsync(Guid id);
    }

}
