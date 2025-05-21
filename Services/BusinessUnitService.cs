using AutoMapper;
using Mawared.DTOs.BusinessUnit;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace Mawared.Services
{
    public class BusinessUnitService : IBusinessUnitService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDuplicateChecker _duplicateChecker;
        public BusinessUnitService(IUnitOfWork unitOfWork, IMapper mapper,IDuplicateChecker duplicateChecker)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _duplicateChecker = duplicateChecker;
        }

        public async Task<IEnumerable<BusinessUnitResponseDto>> GetAllAsync(Guid companyId)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null)
            {
                throw new KeyNotFoundException($"company with id {companyId} not found");
            }

            var units = await _unitOfWork.BusinessUnitRepository.GetAllAsync(companyId);
            return _mapper.Map<IEnumerable<BusinessUnitResponseDto>>(units);
        }

        public async Task<BusinessUnitResponseDto> GetByIdAsync(Guid id)
        {
            var unit = await _unitOfWork.BusinessUnitRepository.GetByIdAsync(id);
            return _mapper.Map<BusinessUnitResponseDto>(unit);
        }

        public async Task<Guid> CreateAsync(BusinessUnitCreateDto businessUnitDto)
        {
            var businessUnit = _mapper.Map<BusinessUnit>(businessUnitDto);
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(businessUnitDto.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException($"company with id {businessUnitDto.CompanyId} not found");
            }


            bool isDuplicate = await _duplicateChecker.IsDuplicateAsync<BusinessUnit>(businessUnit);

            if (isDuplicate)
                throw new InvalidOperationException("there is a businessUnit exists in this company with the same name.");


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

        public async Task<bool> UpdateBusinessUnitAsync( BusinessUnitUpdateDto businessUnitDto)
        {
            var businessUnitEntity = await _unitOfWork.BusinessUnitRepository.GetByIdAsync(businessUnitDto.Id);
            if (businessUnitEntity == null) return false;

            if (businessUnitDto.ManagerId != null)
            {
                var manager = await _unitOfWork.UserRepository.GetUserByIdAsync(businessUnitDto.ManagerId);
                if (manager == null)
                {
                    throw new KeyNotFoundException($"manager with id {businessUnitDto.ManagerId} not found");
                }
            }

            businessUnitEntity.UpdatedAt = DateTime.UtcNow;
            businessUnitEntity.NameAr = businessUnitDto.NameAr ?? businessUnitEntity.NameAr;
            businessUnitEntity.NameEn = businessUnitDto.NameEn ?? businessUnitEntity.NameEn;
            businessUnitEntity.Description = businessUnitDto.Description ?? businessUnitEntity.Description;
            businessUnitEntity.ManagerId = businessUnitDto.ManagerId ?? businessUnitEntity.ManagerId;

            _unitOfWork.BusinessUnitRepository.UpdateBusinessUnit(businessUnitEntity);

            return await _unitOfWork.Complete();
        }

    }



}
