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
            try
            {
                var departments = await _departmentService.GetAllDepartmentsAsync(companyId);
                return Ok(departments);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {   
                return BadRequest(ex.Message);
            }  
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
            try
            {
                var id = await _departmentService.CreateDepartmentAsync(departmentDto);
                return Ok(id);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {   
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id,[FromBody] DepartmentUpdateDto departmentDto)
        {
            try
            {
                var success = await _departmentService.UpdateDepartmentAsync(id, departmentDto);
                return success ? NoContent() : NotFound();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            } 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var success = await _departmentService.DeleteDepartmentAsync(id);
            return success ? NoContent() : NotFound();
        }
    }

}
