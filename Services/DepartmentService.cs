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
            var departments = await _unitOfWork.DepartmentRepository.GetAllAsync(companyId);
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }

        public async Task<DepartmentDto> GetDepartmentByIdAsync(Guid id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task CreateDepartmentAsync(DepartmentDto departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            await _unitOfWork.DepartmentRepository.AddAsync(department);
        }

        public async Task UpdateDepartmentAsync(Guid id, DepartmentDto departmentDto)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null) return;

            _mapper.Map(departmentDto, department);
            await _unitOfWork.DepartmentRepository.UpdateAsync(department);
        }

        public async Task DeleteDepartmentAsync(Guid id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null) return;

            await _unitOfWork.DepartmentRepository.DeleteAsync(department);
        }
    }

}
