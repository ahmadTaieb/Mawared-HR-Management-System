using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDuplicateChecker _duplicateChecker;

        public LocationService(IUnitOfWork unitOfWork, IMapper mapper,IDuplicateChecker duplicateChecker)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _duplicateChecker = duplicateChecker;
        }
        public async Task<IEnumerable<LocationDto>> GetByCompanyAsync(Guid companyId)
        {
            var company =await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null)
            {   
                throw new KeyNotFoundException($"company with id {companyId} not found");
            }

            var locations = await _unitOfWork.LocationRepository.GetByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<LocationDto>>(locations);
        }

        public async Task<LocationDto?> GetByIdAsync(Guid id)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            return _mapper.Map<LocationDto>(location);
        }

        public async Task<Guid> CreateAsync( CreateLocationDto dto)
        {
            var location = _mapper.Map<Location>(dto);

            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(dto.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException($"company with id {dto.CompanyId} not found");
            }

            bool isDuplicate = await _duplicateChecker.IsDuplicateAsync<Location>(location);

            if (isDuplicate)
            {
                throw new InvalidOperationException("there is a location with the same name in this company");
            }


            if (dto.ParentId == null)
            {
                location.Level = 1;
                location.ManagerId = dto.ManagerId;
            }
            else
            {
                var parent = await _unitOfWork.LocationRepository.GetByIdAsync(dto.ParentId.Value);
                if (parent == null) throw new KeyNotFoundException("Parent location not found");
                location.Level = parent.Level + 1;
                if (location.Level > 3)
                    throw new BadHttpRequestException("can not add location with level more than 3");
            }
            if(dto.ManagerId != null)
            {
                var manager = await _unitOfWork.UserRepository.GetUserByIdAsync(dto.ManagerId);
                if (manager == null) throw new KeyNotFoundException($"manager with id {dto.ManagerId} not found");
            }
            var id = await _unitOfWork.LocationRepository.AddAsync(location);

            
            await _unitOfWork.Complete();
            return id;
        }

        public async Task UpdateAsync(Guid id, UpdateLocationDto dto)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new KeyNotFoundException($"Location with id {id} not found");

            if (!string.IsNullOrWhiteSpace(dto.NameAr)) location.NameAr = dto.NameAr;
            if (!string.IsNullOrWhiteSpace(dto.NameEn)) location.NameEn = dto.NameEn;
            if (dto.ManagerId.HasValue) location.ManagerId = dto.ManagerId;
            if (dto.ParentId.HasValue)
            {
                var parent = await _unitOfWork.LocationRepository.GetByIdAsync(dto.ParentId.Value);
                if (parent == null) throw new KeyNotFoundException($"Parent location with id {dto.ParentId} not found");
                location.ParentId = parent.Id;
                location.Level = parent.Level + 1;

                if (location.Level > 3)
                    throw new BadHttpRequestException("can not set level more than 3");
            }

            location.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.LocationRepository.UpdateAsync(location);
            await _unitOfWork.Complete();
        }


        public async Task DeleteAsync(Guid id)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new KeyNotFoundException("Location not found");

            await _unitOfWork.LocationRepository.RemoveAsync(location);
            await _unitOfWork.Complete();
        }
    }

}

