using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(Guid companyId);
        Task<DepartmentDto> GetDepartmentByIdAsync(Guid id);
        Task CreateDepartmentAsync(DepartmentDto departmentDto);
        Task UpdateDepartmentAsync(Guid id, DepartmentDto departmentDto);
        Task DeleteDepartmentAsync(Guid id);
    }

}
