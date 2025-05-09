using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ILocationRepository
    {
        Task<Location?> GetByIdAsync(Guid id);
        Task<IEnumerable<Location>> GetByCompanyAsync(Guid companyId);
        Task<Guid> AddAsync(Location location);
        Task UpdateAsync(Location location);
        Task RemoveAsync(Location location);
    }

}
