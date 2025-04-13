using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegistrationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RegistrationDto>> GetAllRegistrationsAsync()
        {
            var registrations = await _unitOfWork.RegistrationRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RegistrationDto>>(registrations);
        }

        public async Task<RegistrationDto?> GetRegistrationByIdAsync(Guid id)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(id);
            return registration == null ? null : _mapper.Map<RegistrationDto>(registration);
        }

        public async Task<IEnumerable<RegistrationDto>> GetRegistrationsByCompanyIdAsync(Guid companyId)
        {
            var registrations = await _unitOfWork.RegistrationRepository.GetByCompanyIdAsync(companyId);
            return _mapper.Map<IEnumerable<RegistrationDto>>(registrations);
        }

        public async Task<bool> CreateRegistrationAsync(RegistrationDto registrationDto)
        {
            var registration = _mapper.Map<Registration>(registrationDto);
            await _unitOfWork.RegistrationRepository.AddAsync(registration);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateRegistrationAsync(Guid id, RegistrationDto registrationDto)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(id);
            if (registration == null) return false;

            _mapper.Map(registrationDto, registration);
            _unitOfWork.RegistrationRepository.Update(registration);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> DeleteRegistrationAsync(Guid id)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(id);
            if (registration == null) return false;

            _unitOfWork.RegistrationRepository.Remove(registration);
            return await _unitOfWork.Complete();
        }
    }

}
