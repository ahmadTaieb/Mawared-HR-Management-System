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
        private readonly IUserRepository _userRepository;

        public EducationService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IUserRepository userRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<EducationDto>> GetByUserIdAsync(Guid userId)
        {
                var user = await _unitOfWork.UserRepository.GetUserByIdAsync(userId);
            if (user is null)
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

        public async Task<EducationDto> CreateAsync(EducationCreateDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetUserByIdAsync(dto.AppUserId);
            if (user is null)
                throw new KeyNotFoundException("User not found");

            var education = _mapper.Map<Education>(dto);
            await _unitOfWork.EducationRepository.AddAsync(education);
            await _unitOfWork.Complete();

            return _mapper.Map<EducationDto>(education);
        }

        public async Task<bool> UpdateAsync(Guid id, EducationUpdateDto dto)
        {
            

            var e = await _unitOfWork.EducationRepository.GetByIdAsync(id);
            if (e == null)
                return false;

            _mapper.Map(dto, e);

            await _unitOfWork.EducationRepository.UpdateAsync(e);
            return await _unitOfWork.Complete();
        }
        
        public async Task<bool> DeleteAsync(Guid id)
        {
            var education = await _unitOfWork.EducationRepository.GetByIdAsync(id);
            if (education == null)
                return false;

            await _unitOfWork.EducationRepository.DeleteAsync(education);
            return await _unitOfWork.Complete();
        }
    }
}
