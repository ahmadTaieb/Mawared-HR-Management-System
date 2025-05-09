using AutoMapper;
using Mawared.Data;
using Mawared.DTOs;
using Mawared.DTOs.Company;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class CompanyService( IMapper mapper, IUnitOfWork unitOfWork) : ICompanyService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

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
            company.AdminEmail =(await _unitOfWork.UserRepository.GetUserByUsernameAsync(company.AdminEmail)).UserName;

            await _unitOfWork.CompanyRepository.AddCompanyAsync(company);
            await _unitOfWork.Complete();

            return _mapper.Map<CompanyResponseDto>(company);
        }

        public async Task<bool> UpdateGeneralInformationAsync(Guid id, GeneralInformationDto companyDto)
        {
            var existingOrg = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (existingOrg is null) return false;

            _mapper.Map(companyDto, existingOrg);
            _unitOfWork.CompanyRepository.UpdateCompany(existingOrg);
            return await _unitOfWork.Complete();
        }
        public async Task<bool> UpdateContactInformationAsync(Guid id, ContactInformationDto companyDto)
        {
            var existingOrg = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (existingOrg is null) return false;

            _mapper.Map(companyDto, existingOrg);
            _unitOfWork.CompanyRepository.UpdateCompany(existingOrg);
            return await _unitOfWork.Complete();
        }


        public async Task<bool> DeleteCompanyAsync(Guid id)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            if (company is null) return false;

            _unitOfWork.CompanyRepository.DeleteCompany(company);
            return await _unitOfWork.Complete();
        }
        public async Task UploadLogoAsync(Guid companyId, IFormFile file)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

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
            await _unitOfWork.Complete();
        }

        public async Task RemoveLogoAsync(Guid companyId)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            if (!string.IsNullOrEmpty(company.LogoUrl))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", company.LogoUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                company.LogoUrl = null;
                _unitOfWork.CompanyRepository.UpdateCompany(company);
                await _unitOfWork.Complete();
            }
        }


    }
}
