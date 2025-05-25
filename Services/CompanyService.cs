using AutoMapper;
using Mawared.Data;
using Mawared.DTOs;
using Mawared.DTOs.Company;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace Mawared.Services
{
    public class CompanyService( IMapper mapper, IUnitOfWork unitOfWork , UserManager<AppUser> userManager) : ICompanyService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly UserManager<AppUser> _userManager = userManager;

        public async Task<CompanyResponseDto> GetCompanyByIdAsync(Guid id)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            return company is null ? null : _mapper.Map<CompanyResponseDto>(company);
        }

        public async Task<List<CompanyResponseDto>> GetAllCompanysAsync()
        {
            var companys = await _unitOfWork.CompanyRepository.GetAllCompanysAsync();
            return _mapper.Map<List<CompanyResponseDto>>(companys);
        }

        public async Task<CompanyResponseDto> CreateCompanyAsync(CompanyDto companyDto)
        {
            var isAdminExists =await _unitOfWork.UserRepository.GetUserByIdAsync(companyDto.AdminId);
            if (isAdminExists == null)
            {
                throw new KeyNotFoundException("admin not found");
            }
            
            var company = _mapper.Map<Company>(companyDto);
            company.Id = Guid.NewGuid();

            Guid? check =await _unitOfWork.AreaRepository.CheckAreaIfExists(companyDto.Area.Country, companyDto.Area.Region, companyDto.Area.City, companyDto.Area.AddressAr, companyDto.Area.AddressEn);
            if (check != null)
            {
                company.AreaId = (Guid)check;
            }
            else
            {
                company.AreaId =await _unitOfWork.AreaRepository.CreateArea(new Area
                {
                    Country = companyDto.Area.Country,
                    Region = companyDto.Area.Region,
                    City = companyDto.Area.City,
                    AddressAr = companyDto.Area.AddressAr ?? null,
                    AddressEn = companyDto.Area.AddressEn ?? null
                });
              
            }
            company.AdminEmail = isAdminExists.UserName;

            await _unitOfWork.CompanyRepository.AddCompanyAsync(company);
            await _unitOfWork.Complete();

            return _mapper.Map<CompanyResponseDto>(company);
        }
        public async Task<Guid> CreateCompanyWithAdminAsync(CompanyDto companyDto, string adminEmail)
        {
            var company = _mapper.Map<Company>(companyDto);
            await _unitOfWork.CompanyRepository.AddCompanyAsync(company);
            await _unitOfWork.Complete();

            var adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                CompanyId = company.Id,
                KnownAs = "Admin",
                FullNameEn = "Company Admin",
                FullNameAr = "مدير الشركة",
                Gender = "Male", 
                City = companyDto.Area.City ?? "",
                Country = companyDto.Area.Country ?? "",
                
            };

            var password = GenerateRandomPassword(); // أو استخدم كلمة مرور ثابتة مؤقتًا
            var result = await _userManager.CreateAsync(adminUser, password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(adminUser, "Admin");

            // يمكنك إرسال كلمة المرور على البريد هنا

            await _unitOfWork.Complete();
            return company.Id;
        }
        private string GenerateRandomPassword(int length = 8)
        {
            const string AllowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*";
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

        public async Task<bool> UpdateGeneralInformationAsync(Guid id, GeneralInformationDto dto)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (company is null) return false;

            if (!string.IsNullOrEmpty(dto.NameAr)) company.NameAr = dto.NameAr;
            if (!string.IsNullOrEmpty(dto.NameEn)) company.NameEn = dto.NameEn;
            if (!string.IsNullOrEmpty(dto.BrandNameEn)) company.BrandNameEn = dto.BrandNameEn;
            if (!string.IsNullOrEmpty(dto.BrandNameAr)) company.BrandNameAr = dto.BrandNameAr;
            if (!string.IsNullOrEmpty(dto.MedicalInsuranceProviders)) company.MedicalInsuranceProviders = dto.MedicalInsuranceProviders;
            if (!string.IsNullOrEmpty(dto.CurrencyType)) company.CurrencyType = dto.CurrencyType;

            var area = await _unitOfWork.AreaRepository.GetAreaByIdAsync(id);

            Guid? check = await _unitOfWork.AreaRepository.CheckAreaIfExists(dto.Country ?? company.Area.Country, dto.Region ?? company.Area.Region, dto.City ?? company.Area.City, dto.AddressAr ?? company.Area.AddressAr, dto.AddressEn ?? company.Area.AddressEn);
            if (check != null)
            {
                company.AreaId = (Guid)check;
            }
            else
            {
                company.AreaId = await _unitOfWork.AreaRepository.CreateArea(new Area
                {
                    Country = dto.Country,
                    Region = dto.Region,
                    City = dto.City,
                    AddressAr = dto.AddressAr ?? null,
                    AddressEn = dto.AddressEn ?? null
                });

            }
            
            _unitOfWork.CompanyRepository.UpdateCompany(company);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> UpdateContactInformationAsync(Guid id, ContactInformationDto dto)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (company is null) return false;

            if (!string.IsNullOrEmpty(dto.ContactNumber)) company.ContactNumber = dto.ContactNumber;
            if (!string.IsNullOrEmpty(dto.Email)) company.Admin.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.WebSiteUrl)) company.WebSiteUrl = dto.WebSiteUrl;
            if (!string.IsNullOrEmpty(dto.FaxNumber)) company.FaxNumber = dto.FaxNumber;
            if (!string.IsNullOrEmpty(dto.PostalCode)) company.PostalCode = dto.PostalCode;
            if (!string.IsNullOrEmpty(dto.PO_box)) company.PO_box = dto.PO_box;
            if (!string.IsNullOrEmpty(dto.ContactPerson)) company.Admin.KnownAs = dto.ContactPerson;

            _unitOfWork.CompanyRepository.UpdateCompany(company);
            return await _unitOfWork.Complete();
        }



        public async Task<bool> DeleteCompanyAsync(Guid id)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (company is null) return false;

            _unitOfWork.CompanyRepository.DeleteCompany(company);
            return await _unitOfWork.Complete();
        }
        public async Task<bool> UploadLogoAsync(Guid companyId, IFormFile file)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) return false;

            if (file.Length > 100 * 1024 * 1024)
                throw new Exception("File size exceeds 100 MB.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new Exception("Invalid file type. Allowed: jpg, jpeg, png, gif");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

           
            if (!string.IsNullOrEmpty(company.LogoUrl))
            {
                var oldLogoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", company.LogoUrl.TrimStart('/'));
                if (File.Exists(oldLogoPath))
                {
                    File.Delete(oldLogoPath);
                }
            }

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            company.LogoUrl = $"/uploads/logos/{uniqueFileName}";
            _unitOfWork.CompanyRepository.UpdateCompany(company);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> RemoveLogoAsync(Guid companyId)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) return false;

            if (!string.IsNullOrEmpty(company.LogoUrl))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", company.LogoUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                company.LogoUrl = null;
                _unitOfWork.CompanyRepository.UpdateCompany(company);
                
            }
            return await _unitOfWork.Complete();
        }


    }
}
