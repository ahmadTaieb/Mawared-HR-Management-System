using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IRegistrationRepository
    {
        Task<IEnumerable<Registration>> GetAllAsync();
        Task<Registration?> GetByIdAsync(Guid id);
        Task<IEnumerable<Registration>> GetByCompanyIdAsync(Guid companyId);
        Task<Guid> AddAsync(Registration registration);
        Task Update(Registration registration);
        Task Remove(Registration registration);
    }


}
