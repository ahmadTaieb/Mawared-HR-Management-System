using AutoMapper;
using Mawared.DTOs;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class CompanyNotificationSettingsService : ICompanyNotificationSettingsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CompanyNotificationSettingsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CompanyNotificationSettingsDto> GetSettingsAsync(Guid companyId)
        {
            var settings = await _unitOfWork.CompanyNotificationSettingsRepository.GetByCompanyIdAsync(companyId);
            return _mapper.Map<CompanyNotificationSettingsDto>(settings);
        }

        public async Task UpdateSettingsAsync(Guid companyId, CompanyNotificationSettingsDto settingsDto)
        {
            var settings = await _unitOfWork.CompanyNotificationSettingsRepository.GetByCompanyIdAsync(companyId);
            if (settings == null) return;

            _mapper.Map(settingsDto, settings);
            await _unitOfWork.CompanyNotificationSettingsRepository.UpdateAsync(settings);
        }
    }

}
