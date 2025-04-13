using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : BaseApiController
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetByCompany(Guid companyId)
        {
            return Ok(await _locationService.GetByCompanyAsync(companyId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LocationDto>> GetById(Guid id)
        {
            var location = await _locationService.GetByIdAsync(id);
            return location == null ? NotFound() : Ok(location);
        }

        [HttpPost("company/{companyId}")]
        public async Task<IActionResult> Create(Guid companyId, CreateLocationDto dto)
        {
            await _locationService.CreateAsync(companyId, dto);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateLocationDto dto)
        {
            await _locationService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _locationService.DeleteAsync(id);
            return NoContent();
        }
    }

}
