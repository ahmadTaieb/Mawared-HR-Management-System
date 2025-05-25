using Mawared.DTOs.Asset;
using Mawared.Entities;
using Mawared.Interfaces;
using Mawared.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _service;

        public AssetController(IAssetService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] AssetCreateDto dto)
        {
            try
            {
                var id = await _service.CreateAsync(dto);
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

        [HttpPut]
        public async Task<IActionResult> Update( [FromBody] AssetUpdateDto dto)
        {
            try
            {
                await _service.UpdateAsync( dto);
                return NoContent();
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
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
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
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                return Ok(await _service.GetByIdAsync(id));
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

        [HttpGet("status/{status}")]
        public async Task<IActionResult> FilterByStatus(AssetStatus status)
        {
            return Ok(await _service.FilterByStatusAsync(status));
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAssetsByUser(Guid userId, [FromQuery] AssetStatus? status = null)
        {
            try
            {
                var result = await _service.GetAssetsByUserAsync(userId, status);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound( ex.Message );
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetAssetsByCompany(Guid companyId, [FromQuery] AssetStatus? status = null)
        {
            try
            {
                var result = await _service.GetAssetsByCompanyIdAsync(companyId, status);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound( ex.Message );
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
