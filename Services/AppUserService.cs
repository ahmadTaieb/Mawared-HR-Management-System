using AutoMapper;
using Mawared.Data;
using Mawared.DTOs;
using Mawared.DTOs.Employee;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace Mawared.Services
{
    public class AppUserService : IAppUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IFileStorageService _fileStorageService;
        public AppUserService(
            IUnitOfWork unitOfWork,IMapper mapper,UserManager<AppUser> userManager
            , IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _fileStorageService = fileStorageService;
        }
        public async Task<Guid> CreateAsync(RegisterDto userDto, string creatorRole)
        {
            if (await _unitOfWork.UserRepository.UserExistsAsync(userDto.Email))
                throw new InvalidOperationException("Email already exists");

            if (userDto.CompanyId.HasValue)
            {
                var companyExists = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(userDto.CompanyId.Value);
                if (companyExists == null)
                    throw new KeyNotFoundException($"Company with ID {userDto.CompanyId} not found");
            }

            var user = _mapper.Map<AppUser>(userDto);
            user.UserName = userDto.Email;

            var Password = GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            string role = "Member"; 

            if (!string.IsNullOrEmpty(userDto.Role))
            {
                if (creatorRole == "Admin" && (userDto.Role == "Member" || userDto.Role == "Moderator"))
                    role = userDto.Role;
                else if (creatorRole == "Moderator" && userDto.Role == "Member")
                    role = "Member";
            }

            await _userManager.AddToRoleAsync(user, role);

            //TODO : send password to employee email or phone

            await _unitOfWork.Complete();
            return user.Id;
        }
        public async Task<bool> UpdateBasicInfoAsync(Guid userId, UpdateBasicInformationDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

           

            if (!string.IsNullOrEmpty(dto.PersonalEmail)) user.PersonalEmail = dto.PersonalEmail;
            if (!string.IsNullOrEmpty(dto.Phone)) user.Phone = dto.Phone;
            user.Nationality = dto.Nationality;
            user.Religion = dto.Religion;
            user.MaritalStatus = dto.MaritalStatus;
            user.FullNameEn = dto.FullNameEn;
            user.FullNameAr = dto.FullNameAr;

            await _unitOfWork.UserRepository.UpdateAsync(user);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateIdIqamaInfoAsync(Guid userId, UpdateIdIqamaDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.Id_IqamaNumber = dto.Id_IqamaNumber;
            if (!string.IsNullOrEmpty(dto.Id_IqamaIssuePlace)) user.Id_IqamaIssuePlace = dto.Id_IqamaIssuePlace;
            if (dto.Id_IqamaIssueDate.HasValue) user.Id_IqamaIssueDate = dto.Id_IqamaIssueDate;
            if (dto.Id_IqamaIssueExpiry.HasValue) user.Id_IqamaIssueExpiry = dto.Id_IqamaIssueExpiry;
            if (dto.IqamaFile != null) user.IqamaUrl = await _fileStorageService.SaveFileAsync(dto.IqamaFile, "iqama-files");

            await _unitOfWork.UserRepository.UpdateAsync(user);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateAddressInSaudiAsync(Guid userId, UpdateAddressInSaudiDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!string.IsNullOrEmpty(dto.BuildingNumber)) user.BuildingNumber = dto.BuildingNumber;
            if (!string.IsNullOrEmpty(dto.StreatName)) user.StreatName = dto.StreatName;
            if (!string.IsNullOrEmpty(dto.District)) user.District = dto.District;
            if (!string.IsNullOrEmpty(dto.PostalCode)) user.PostalCode = dto.PostalCode;
            if (!string.IsNullOrEmpty(dto.ShortAddress)) user.ShortAddress = dto.ShortAddress;
            if (dto.AddressAttachment != null) user.AddressAttachmentUrl = await _fileStorageService.SaveFileAsync(dto.AddressAttachment, "address-files");

            await _unitOfWork.UserRepository.UpdateAsync(user);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateEmergencyContactAsync(Guid userId, UpdateEmergencyContactDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!string.IsNullOrEmpty(dto.EmergencyContactName)) user.EmergencyContactName = dto.EmergencyContactName;
            if (!string.IsNullOrEmpty(dto.EmergencyContactTelephone)) user.EmergencyContactTelephone = dto.EmergencyContactTelephone;
            if (!string.IsNullOrEmpty(dto.EmergencyContactAddress)) user.EmergencyContactAddress = dto.EmergencyContactAddress;
            if (!string.IsNullOrEmpty(dto.EmergencyContactRelationShip)) user.EmergencyContactRelationShip = dto.EmergencyContactRelationShip;

            await _unitOfWork.UserRepository.UpdateAsync(user);
            return await _unitOfWork.Complete();
        }
        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

            await _fileStorageService.DeleteFileAsync(user.IqamaUrl);
            await _fileStorageService.DeleteFileAsync(user.PassportFile);
            await _fileStorageService.DeleteFileAsync(user.AddressAttachmentUrl);

            await _unitOfWork.UserRepository.DeleteAsync(user);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<IEnumerable<AppUserResponseDto>> GetUsersByCompanyAsync(Guid companyId)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);

            var users = await _unitOfWork.UserRepository.GetCompanyEmployees(companyId);

            return _mapper.Map<IEnumerable<AppUser>, IEnumerable<AppUserResponseDto>>(users);
        }
        public async Task<bool> UpdatePassportAsync(Guid userId, UpdatePassportDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!string.IsNullOrEmpty(dto.PassportNumber))
                user.PassportNumber = dto.PassportNumber;

            if (!string.IsNullOrEmpty(dto.PassportIssuePlace))
                user.PassportIssuePlace = dto.PassportIssuePlace;

            if (dto.PassportIssueDate.HasValue)
                user.PassportIssueDate = dto.PassportIssueDate.Value;

            if (dto.PassportExpiryDate.HasValue)
                user.PassportExpiryDate = dto.PassportExpiryDate.Value;

            if (dto.PassportAttachment != null)
            {
                user.PassportFile = await _fileStorageService.SaveFileAsync(dto.PassportAttachment, "passport-files");
            }

            await _unitOfWork.UserRepository.UpdateAsync(user);
            return await _unitOfWork.Complete();
        }

        private string GenerateRandomPassword(int length = 8)
        {
            const string AllowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*";

            if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Password length must be positive.");

            var password = new StringBuilder();
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] uintBuffer = new byte[sizeof(uint)];

                while (password.Length < length)
                {
                    rng.GetBytes(uintBuffer);
                    uint num = BitConverter.ToUInt32(uintBuffer, 0);
                    password.Append(AllowedChars[(int)(num % (uint)AllowedChars.Length)]);
                }
            }

            return password.ToString();
        }
        public async Task<AppUserResponseDto> GetUserById(Guid userId)
        {
            return  _mapper.Map<AppUserResponseDto>(await _unitOfWork.UserRepository.GetByIdAsync(userId)) ;
        }

    }
}
