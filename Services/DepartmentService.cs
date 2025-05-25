using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDuplicateChecker _duplicateChecker;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper,IDuplicateChecker duplicateChecker)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _duplicateChecker = duplicateChecker;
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

            var user = await _unitOfWork.UserRepository.GetByIdAsync(departmentDto.ManagerId ?? Guid.Empty);
            if (user == null && departmentDto.ManagerId is not null)
            {
                throw new KeyNotFoundException($"manager with id {departmentDto.ManagerId} not found");
            }

            bool isDuplicate = await _duplicateChecker.IsDuplicateAsync<Department>(department);

            if (isDuplicate)
                throw new InvalidOperationException("there is a department exists in this company with the same name");
            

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

            _mapper.Map(dto, department);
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
