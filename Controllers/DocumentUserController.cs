using Mawared.DTOs.DocumentUser;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDocumentsController : ControllerBase
    {
        private readonly IDocumentUserService _service;

        public UserDocumentsController(IDocumentUserService service)
        {
            _service = service;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            try
            {
                var result = await _service.GetByUserIdAsync(userId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "UnExcpected Error", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "UnExcpected Error", detail = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] DocumentUserCreateDto dto)
        {
            try
            {
                var id = await _service.CreateAsync(dto);
                return Ok (id);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest( ex.Message );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "UnExcpected Error", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] DocumentUserUpdateDto dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "UnExcpected Error", detail = ex.Message });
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
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "UnExcpected Error", detail = ex.Message });
            }
        }
    }


}
