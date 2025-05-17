using Mawared.DTOs.BusinessUnit;
using Mawared.Interfaces;
using Mawared.Services;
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
        public async Task<IActionResult> GetAllAsync(Guid companyId)
        {
            try
            {
                var businessUnits = await _businessUnitService.GetAllAsync(companyId);
                return businessUnits != null ? Ok(businessUnits) : NotFound();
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var unit = await _businessUnitService.GetByIdAsync(id);
            return unit != null ? Ok(unit) :  NotFound();
            
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody]BusinessUnitCreateDto dto)
        {
            try
            {
                var unit = await _businessUnitService.CreateAsync(dto);
                return Ok(unit);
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
            var success = await _businessUnitService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAsync( [FromBody] BusinessUnitUpdateDto businessUnitDto)
        {
            try
            {
                var success = await _businessUnitService.UpdateBusinessUnitAsync(businessUnitDto);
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
    }

}
