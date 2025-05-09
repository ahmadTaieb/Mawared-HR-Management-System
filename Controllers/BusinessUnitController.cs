using Mawared.DTOs;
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
        public async Task<ActionResult<IEnumerable<BusinessUnitDto>>> GetAll(Guid companyId)
        {
            var businessUnits =await _businessUnitService.GetAllAsync(companyId);
            return businessUnits != null ? Ok(businessUnits) : NotFound();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BusinessUnitDto>> GetById(Guid id)
        {
            var unit = await _businessUnitService.GetByIdAsync(id);
            return unit != null ? Ok(unit) :  NotFound();
            
        }

        [HttpPost]
        public async Task<ActionResult<BusinessUnitDto>> Create([FromBody]BusinessUnitDto dto)
        {
            var unit = await _businessUnitService.CreateAsync(dto);
            return Ok(unit);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _businessUnitService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] BusinessUnitDto businessUnitDto)
        {
            var success = await _businessUnitService.UpdateBusinessUnitAsync(id, businessUnitDto);
            return success ? NoContent() : NotFound();
        }
    }

}
