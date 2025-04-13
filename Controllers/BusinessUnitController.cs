using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BusinessUnitController : BaseApiController
    {
        private readonly IBusinessUnitService _businessUnitService;

        public BusinessUnitController(IBusinessUnitService businessUnitService)
        {
            _businessUnitService = businessUnitService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessUnitDto>>> GetAll()
        {
            return Ok(await _businessUnitService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BusinessUnitDto>> GetById(Guid id)
        {
            var unit = await _businessUnitService.GetByIdAsync(id);
            if (unit == null) return NotFound();
            return Ok(unit);
        }

        [HttpPost]
        public async Task<ActionResult<BusinessUnitDto>> Create(BusinessUnitDto dto)
        {
            var unit = await _businessUnitService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = unit.Id }, unit);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _businessUnitService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
