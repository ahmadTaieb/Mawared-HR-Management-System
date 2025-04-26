using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LocationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<LocationDto>> GetByCompanyAsync(Guid companyId)
        {
            var locations = await _unitOfWork.LocationRepository.GetByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<LocationDto>>(locations);
        }

        public async Task<LocationDto?> GetByIdAsync(Guid id)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            return _mapper.Map<LocationDto>(location);
        }

        public async Task CreateAsync(Guid companyId, CreateLocationDto dto)
        {
            var location = _mapper.Map<Location>(dto);
            location.CompanyId = companyId;

            if (dto.ParentId == null)
            {
                location.Level = 1;
                location.ManagerId = null;
            }
            else
            {
                var parent = await _unitOfWork.LocationRepository.GetByIdAsync(dto.ParentId.Value);
                if (parent == null) throw new Exception("Parent location not found");
                location.Level = parent.Level + 1;
            }

            await _unitOfWork.LocationRepository.AddAsync(location);
            
            await _unitOfWork.Complete();
        }

        public async Task UpdateAsync(Guid id, UpdateLocationDto dto)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new Exception("Location not found");

            location.Name = dto.Name;
            location.ManagerId = dto.ManagerId;

            _unitOfWork.LocationRepository.Update(location);
            await _unitOfWork.Complete();
        }

        public async Task DeleteAsync(Guid id)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new Exception("Location not found");

            _unitOfWork.LocationRepository.Remove(location);
            await _unitOfWork.Complete();
        }
    }

}

