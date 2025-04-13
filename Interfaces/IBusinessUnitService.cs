using Mawared.DTOs;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IBusinessUnitService
    {
        Task<IEnumerable<BusinessUnitDto>> GetAllAsync();
        Task<BusinessUnitDto> GetByIdAsync(Guid id);
        Task<BusinessUnitDto> CreateAsync(BusinessUnitDto businessUnitDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateBusinessUnitAsync(Guid id, BusinessUnitDto businessUnitDto);
    }



}
