using Mawared.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Interfaces
{
    public interface ISalaryRepository 
    {
        Task AddAsync(Salary salary);
        Task<IEnumerable<Salary>> GetAllWithComponentsAsync();
        Task<Salary?> GetWithComponentsByIdAsync(Guid id);
        Task Update(Salary salary);
        Task<IEnumerable<Salary>> GetByUserIdAsync(Guid userId);
        
        Task DeleteComponentsBySalaryId(Guid salaryId);
        Task Attach(Salary salary);
        Task MarkAsModified(Salary salary);
        Task<bool> ExistsAsync(Guid id);
        Task<Salary?> GetByIdNoTrackingAsync(Guid id);

    }

}
