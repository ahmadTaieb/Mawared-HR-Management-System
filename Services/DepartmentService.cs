using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(Guid companyId)
        {
            var company =await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null)
            {   
                throw new KeyNotFoundException($"company with id {companyId} not found");
            }
            var departments = await _unitOfWork.DepartmentRepository.GetAllAsync(companyId);
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }

        public async Task<DepartmentDto> GetDepartmentByIdAsync(Guid id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task<Guid> CreateDepartmentAsync(DepartmentCreateDto departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var company =await _unitOfWork.CompanyRepository.GetCompanyByIdAsync(departmentDto.CompanyId);
            if(company == null)
            {
                throw new KeyNotFoundException($"company with id {departmentDto.CompanyId} not found");
            }

            await _unitOfWork.DepartmentRepository.AddAsync(department);
            await _unitOfWork.Complete();
            return department.Id;
        }

        public async Task<bool> UpdateDepartmentAsync(Guid id, DepartmentUpdateDto dto)
        {
            var company = await _unitOfWork.CompanyRepository.GetCompanyByIdAsync((Guid)dto.CompanyId);
            if (company == null)
            {
                throw new KeyNotFoundException($"company with id {id} not found");
            }

            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null) return false;

            if (!string.IsNullOrEmpty(dto.NameAr)) department.NameAr = dto.NameAr;
            if (!string.IsNullOrEmpty(dto.NameEn)) department.NameEn = dto.NameEn;
            if (!string.IsNullOrEmpty(dto.Category)) department.Category = dto.Category;
            if (dto.CompanyId.HasValue) department.CompanyId = dto.CompanyId.Value;
            if (dto.ManagerId.HasValue) department.ManagerId = dto.ManagerId.Value;
            if (dto.ParentDepartmentId.HasValue) department.ParentDepartmentId = dto.ParentDepartmentId.Value;

            department.UpdatedAt = DateTime.UtcNow;

            _mapper.Map(departmentDto, department);
            department.UpdatedAt = DateTime.Now;
            await _unitOfWork.DepartmentRepository.UpdateAsync(department);
            return await _unitOfWork.Complete();
        }


        public async Task<bool> DeleteDepartmentAsync(Guid id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null) return false;

            await _unitOfWork.DepartmentRepository.DeleteAsync(department);

            return await _unitOfWork.Complete();
        }
    }

}
