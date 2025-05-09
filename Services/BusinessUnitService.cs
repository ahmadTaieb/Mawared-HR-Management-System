using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Services
{
    public class BusinessUnitService : IBusinessUnitService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BusinessUnitService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BusinessUnitDto>> GetAllAsync(Guid companyId)
        {
            var units = await _unitOfWork.BusinessUnitRepository.GetAllAsync(companyId);
            return _mapper.Map<IEnumerable<BusinessUnitDto>>(units);
        }

        public async Task<BusinessUnitDto> GetByIdAsync(Guid id)
        {
            var unit = await _unitOfWork.BusinessUnitRepository.GetByIdAsync(id);
            return _mapper.Map<BusinessUnitDto>(unit);
        }

        public async Task<Guid> CreateAsync(BusinessUnitDto businessUnitDto)
        {
            var businessUnit = _mapper.Map<BusinessUnit>(businessUnitDto);
            await _unitOfWork.BusinessUnitRepository.AddBusinessUnitAsync(businessUnit);
            await _unitOfWork.Complete();
            return businessUnit.Id;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var unit = await _unitOfWork.BusinessUnitRepository.GetByIdAsync(id);
            if (unit == null) return false;

            _unitOfWork.BusinessUnitRepository.Remove(unit);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateBusinessUnitAsync(Guid id, BusinessUnitDto businessUnitDto)
        {
            var businessUnit = await _unitOfWork.BusinessUnitRepository.GetByIdAsync(id);
            if (businessUnit == null) return false;

            businessUnit.UpdatedAt = DateTime.UtcNow;
            _mapper.Map(businessUnitDto, businessUnit); 
            _unitOfWork.BusinessUnitRepository.UpdateBusinessUnit(businessUnit);

            return await _unitOfWork.Complete();
        }

    }



}
