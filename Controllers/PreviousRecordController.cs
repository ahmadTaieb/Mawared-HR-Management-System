using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreviousRecordController : ControllerBase
    {
        private readonly IPreviousRecordService _previousRecordService;

        public PreviousRecordController(IPreviousRecordService previousRecordService)
        {
            _previousRecordService = previousRecordService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] PreviousRecord previousRecord)
        {
            if (previousRecord == null)
            {
                return BadRequest("PreviousRecord cannot be null.");
            }

            try
            {
                await _previousRecordService.AddAsync(previousRecord);
                return Ok("Previous record added successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            try
            {
                var records = await _previousRecordService.GetAllByUserIdAsync(userId);
                return Ok(records);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
