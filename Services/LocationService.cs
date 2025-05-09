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

        public async Task<Guid> CreateAsync( CreateLocationDto dto)
        {
            var location = _mapper.Map<Location>(dto);
            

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
                if (location.Level > 3)
                    throw new BadHttpRequestException("can not add location with level more than 3");
            }

            var id = await _unitOfWork.LocationRepository.AddAsync(location);
            
            await _unitOfWork.Complete();
            return id;
        }

        public async Task UpdateAsync(Guid id, UpdateLocationDto dto)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new Exception("Location not found");

            _mapper.Map(dto, location); 

            location.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.LocationRepository.UpdateAsync(location);
            await _unitOfWork.Complete();
        }

        public async Task DeleteAsync(Guid id)
        {
            var location = await _unitOfWork.LocationRepository.GetByIdAsync(id);
            if (location == null) throw new Exception("Location not found");

            await _unitOfWork.LocationRepository.RemoveAsync(location);
            await _unitOfWork.Complete();
        }
    }

}

