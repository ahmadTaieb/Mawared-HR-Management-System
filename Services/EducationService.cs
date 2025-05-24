using AutoMapper;
using Mawared.DTOs.Employee;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class EducationService : IEducationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAppUserRepository _userRepository;

        public EducationService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAppUserRepository userRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<EducationDto>> GetByUserIdAsync(Guid userId)
        {
            if (!await _unitOfWork.UserRepository.UserExistsAsync(userId.ToString()))
                throw new KeyNotFoundException("User not found");

            var educations = await _unitOfWork.EducationRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<EducationDto>>(educations);
        }

        public async Task<EducationDto> GetByIdAsync(Guid id)
        {
            var education = await _unitOfWork.EducationRepository.GetByIdAsync(id);
            if (education == null)
                throw new KeyNotFoundException("Education record not found");

            return _mapper.Map<EducationDto>(education);
        }

        public async Task<EducationDto> CreateAsync(EducationDto dto)
        {
            if (!await _unitOfWork.UserRepository.UserExistsAsync(dto.AppUserId.ToString()))
                throw new KeyNotFoundException("User not found");

            var education = _mapper.Map<Education>(dto);
            await _unitOfWork.EducationRepository.AddAsync(education);
            await _unitOfWork.Complete();

            return _mapper.Map<EducationDto>(education);
        }

        public async Task<bool> UpdateAsync(Guid id, EducationDto dto)
        {
            if (!await _unitOfWork.EducationRepository.ExistsAsync(id))
                return false;

            var education = _mapper.Map<Education>(dto);
            education.Id = id;

            _unitOfWork.EducationRepository.UpdateAsync(education);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var education = await _unitOfWork.EducationRepository.GetByIdAsync(id);
            if (education == null)
                return false;

            _unitOfWork.EducationRepository.DeleteAsync(education);
            return await _unitOfWork.Complete();
        }
    }
}
