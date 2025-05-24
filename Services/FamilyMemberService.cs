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
        private readonly IAppUserRepository _userRepository;

        public FamilyMemberService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAppUserRepository userRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<FamilyMemberDto>> GetByUserIdAsync(Guid userId)
        {
            if (!await _unitOfWork.UserRepository.UserExistsAsync(userId.ToString()))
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

        public async Task<FamilyMemberDto> CreateAsync(FamilyMemberDto dto)
        {
            if (!await _unitOfWork.UserRepository.UserExistsAsync(dto.AppUserId.ToString()))
                throw new KeyNotFoundException("User not found");

            var member = _mapper.Map<FamilyMember>(dto);
            await _unitOfWork.FamilyMemberRepository.AddAsync(member);
            await _unitOfWork.Complete();

            return _mapper.Map<FamilyMemberDto>(member);
        }

        public async Task<bool> UpdateAsync(Guid id, FamilyMemberDto dto)
        {
            if (await _unitOfWork.FamilyMemberRepository.GetByIdAsync(id) is null)
                return false;

            var member = _mapper.Map<FamilyMember>(dto);
            member.Id = id;

            await _unitOfWork.FamilyMemberRepository.UpdateAsync(member);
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
