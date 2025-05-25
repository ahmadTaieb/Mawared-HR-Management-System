using AutoMapper;
using Mawared.DTOs.Employee;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class FamilyMemberService : IFamilyMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public FamilyMemberService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IUserRepository userRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<FamilyMemberDto>> GetByUserIdAsync(Guid userId)
        {
            var user = await _unitOfWork.UserRepository.GetUserByIdAsync(userId);
            if (user is null)
                throw new KeyNotFoundException("User not found");

            var members = await _unitOfWork.FamilyMemberRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<FamilyMemberDto>>(members);
        }

        public async Task<FamilyMemberDto> GetByIdAsync(Guid id)
        {
            var member = await _unitOfWork.FamilyMemberRepository.GetByIdAsync(id);
            if (member == null)
                throw new KeyNotFoundException("Family member not found");

            return _mapper.Map<FamilyMemberDto>(member);
        }

        public async Task<FamilyMemberDto> CreateAsync(CreateFamilyMemberDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetUserByIdAsync(dto.AppUserId);
            if (user is null)
                throw new KeyNotFoundException("User not found");

            var member = _mapper.Map<FamilyMember>(dto);
            await _unitOfWork.FamilyMemberRepository.AddAsync(member);
            await _unitOfWork.Complete();

            return _mapper.Map<FamilyMemberDto>(member);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateFamilyMemberDto dto)
        {
            var existing = await _unitOfWork.FamilyMemberRepository.GetByIdAsync(id);
            if (existing is null) return false;

            _mapper.Map(dto, existing); 
            await _unitOfWork.FamilyMemberRepository.UpdateAsync(existing);
            return await _unitOfWork.Complete();
        }


        public async Task<bool> DeleteAsync(Guid id)
        {
            var member = await _unitOfWork.FamilyMemberRepository.GetByIdAsync(id);
            if (member == null)
                return false;

            await _unitOfWork.FamilyMemberRepository.DeleteAsync(member);
            return await _unitOfWork.Complete();
        }
    }
}
