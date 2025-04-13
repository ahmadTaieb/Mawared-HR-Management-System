using AutoMapper;
using Mawared.Data;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class CompanyService( IMapper mapper, IUnitOfWork unitOfWork) : ICompanyService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<CompanyDto> GetCompanyByIdAsync(Guid id)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(id);
            return company is null ? null : _mapper.Map<CompanyDto>(company);
        }

        public async Task<List<CompanyDto>> GetAllCompanysAsync()
        {
            var companys = await _unitOfWork.CompanyRepository.GetAllCompanysAsync();
            return _mapper.Map<List<CompanyDto>>(companys);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CompanyDto companyDto)
        {
            var company = _mapper.Map<Company>(companyDto);
            company.Id = Guid.NewGuid();

            await _unitOfWork.CompanyRepository.AddCompanyAsync(company);
            await _unitOfWork.Complete();

            return _mapper.Map<CompanyDto>(company);
        }

        public async Task<bool> UpdateCompanyAsync(Guid id, CompanyDto companyDto)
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
    }
}
