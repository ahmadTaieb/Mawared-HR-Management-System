using Mawared.DTOs;
using Mawared.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Interfaces
{
    public interface IBusinessUnitRepository
    {
        Task<IEnumerable<BusinessUnit>> GetAllAsync(Guid companyId);
        Task<BusinessUnit> GetByIdAsync(Guid id);
        Task AddBusinessUnitAsync(BusinessUnit businessUnit);
        void Remove(BusinessUnit businessUnit);
        void UpdateBusinessUnit(BusinessUnit businessUnit);
        
       

    }


}
