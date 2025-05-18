using Mawared.DTOs.BusinessUnit;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IBusinessUnitService
    {
        Task<IEnumerable<BusinessUnitResponseDto>> GetAllAsync(Guid companyId);
        Task<BusinessUnitResponseDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(BusinessUnitCreateDto businessUnitDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateBusinessUnitAsync( BusinessUnitUpdateDto businessUnitDto);
    }



}
