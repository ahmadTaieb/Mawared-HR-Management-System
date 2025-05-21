using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Registration;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Mawared.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDuplicateChecker _duplicateChecker;
        public RegistrationService(IUnitOfWork unitOfWork, IMapper mapper,IDuplicateChecker duplicateChecker)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _duplicateChecker = duplicateChecker;
        }

        public async Task<IEnumerable<RegistrationDetailsDto>> GetAllRegistrationsAsync()
        {
            var registrations = await _unitOfWork.RegistrationRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RegistrationDetailsDto>>(registrations);
        }

        public async Task<RegistrationDetailsDto?> GetRegistrationByIdAsync(Guid id)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(id);
            return registration == null ? null : _mapper.Map<RegistrationDetailsDto>(registration);
        }

        public async Task<IEnumerable<RegistrationDetailsDto>> GetRegistrationsByCompanyIdAsync(Guid companyId)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) 
            {
                throw new KeyNotFoundException($"company with id {companyId} not found");
            }

            var registrations = await _unitOfWork.RegistrationRepository.GetByCompanyIdAsync(companyId);

            return _mapper.Map<IEnumerable<RegistrationDetailsDto>>(registrations);
        }

        public async Task<Guid> CreateRegistrationAsync(RegistrationCreateDto registrationDto)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(registrationDto.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException($"company with id {registrationDto.CompanyId} not found.");
            }

            var registration = _mapper.Map<Registration>(registrationDto);

            bool isDuplicate = await _duplicateChecker.IsDuplicateAsync<Registration>(registration);

            if (isDuplicate)
                throw new InvalidOperationException("there is a registration exists in this company with the same name.");


            var id = await _unitOfWork.RegistrationRepository.AddAsync(registration);
            await _unitOfWork.Complete();

            return id;
        }


        public async Task<bool> UpdateRegistrationAsync( RegistrationUpdateDto registrationDto)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(registrationDto.Id);
            if (registration == null) return false;

            if (registrationDto.CommercialRegistrationNumber != null)
                registration.CommercialRegistrationNumber = registrationDto.CommercialRegistrationNumber;

            if (registrationDto.NameAr != null)
                registration.NameAr = registrationDto.NameAr;

            if (registrationDto.NameEn != null)
                registration.NameEn = registrationDto.NameEn;

            if (registrationDto.OrganizationType.HasValue)
                registration.OrganizationType = registrationDto.OrganizationType.Value;

            if (registrationDto.Prefix.HasValue)
                registration.Prefix = registrationDto.Prefix.Value;

            if (registrationDto.OrgNoInMinistryOfLabour != null)
                registration.OrgNoInMinistryOfLabour = registrationDto.OrgNoInMinistryOfLabour;

            if (registrationDto.GOSISubscriptionNumber != null)
                registration.GOSISubscriptionNumber = registrationDto.GOSISubscriptionNumber;

            if (registrationDto.ParentRegistrationId.HasValue)
                registration.ParentRegistrationId = registrationDto.ParentRegistrationId.Value;

            registration.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.RegistrationRepository.Update(registration);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> DeleteRegistrationAsync(Guid id)
        {
            var registration = await _unitOfWork.RegistrationRepository.GetByIdAsync(id);
            if (registration == null) return false;

            await _unitOfWork.RegistrationRepository.Remove(registration);
            return await _unitOfWork.Complete();
        }
    }

}
