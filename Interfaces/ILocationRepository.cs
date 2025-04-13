using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ILocationRepository
    {
        Task<Location?> GetByIdAsync(Guid id);
        Task<IEnumerable<Location>> GetByCompanyAsync(Guid companyId);
        Task AddAsync(Location location);
        void Update(Location location);
        void Remove(Location location);
    }

}
