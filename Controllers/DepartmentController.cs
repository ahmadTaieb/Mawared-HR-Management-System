using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DepartmentController : BaseApiController
    {
        private readonly IDepartmentService _departmentservice;

        public DepartmentController(IDepartmentService departmentservice)
        {
            _departmentservice = departmentservice;
        }

        [HttpGet("{companyId}")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll(Guid companyId)
        {
            return Ok(await _departmentservice.GetAllDepartmentsAsync(companyId));
        }

        [HttpGet("details/{id}")]
        public async Task<ActionResult<DepartmentDto>> GetById(Guid id)
        {
            var department = await _departmentservice.GetDepartmentByIdAsync(id);
            return department != null ? Ok(department) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentDto departmentDto)
        {
            await _departmentservice.CreateDepartmentAsync(departmentDto);
            return CreatedAtAction(nameof(GetById), new { id = departmentDto.Id }, departmentDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, DepartmentDto departmentDto)
        {
            await _departmentservice.UpdateDepartmentAsync(id, departmentDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _departmentservice.DeleteDepartmentAsync(id);
            return NoContent();
        }
    }

}
