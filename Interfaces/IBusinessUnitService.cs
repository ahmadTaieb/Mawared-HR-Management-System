using Mawared.DTOs;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IBusinessUnitService
    {
        Task<IEnumerable<BusinessUnitDto>> GetAllAsync(Guid companyId);
        Task<BusinessUnitDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(BusinessUnitDto businessUnitDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateBusinessUnitAsync(Guid id, BusinessUnitDto businessUnitDto);
    }



}
