using Mawared.DTOs;

namespace Mawared.Interfaces
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationDto>> GetByCompanyAsync(Guid companyId);
        Task<LocationDto?> GetByIdAsync(Guid id);
        Task CreateAsync(Guid companyId, CreateLocationDto dto);
        Task UpdateAsync(Guid id, UpdateLocationDto dto);
        Task DeleteAsync(Guid id);
    }

}
