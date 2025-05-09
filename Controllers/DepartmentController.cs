using AutoMapper;
using Mawared.DTOs;
using Mawared.Interfaces;
using Mawared.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DepartmentController : BaseApiController
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentservice,IMapper mapper)
        {
            _departmentService = departmentservice;
        }

        [HttpGet("{companyId}")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetByCompanyAsync(Guid companyId)
        {
            var departments = await _departmentService.GetAllDepartmentsAsync(companyId);
            return Ok(departments);
        }

        [HttpGet("details/{id}")]
        public async Task<ActionResult<DepartmentDto>> GetByIdAsync(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            return department != null ? Ok(department) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody]DepartmentCreateDto departmentDto)
        {
            var id = await _departmentService.CreateDepartmentAsync(departmentDto);
            return Ok(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id,[FromBody] DepartmentUpdateDto departmentDto)
        {
            var success = await _departmentService.UpdateDepartmentAsync(id, departmentDto);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var success = await _departmentService.DeleteDepartmentAsync(id);
            return success ? NoContent() : NotFound();
        }
    }

}
