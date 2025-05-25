using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduledChangeController : ControllerBase
    {
        private readonly IScheduledChangeService _scheduledChangeService;

        public ScheduledChangeController(IScheduledChangeService scheduledChangeService)
        {
            _scheduledChangeService = scheduledChangeService;
        }

        
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ScheduledChange scheduledChange)
        {
            if (scheduledChange == null)
            {
                return BadRequest("ScheduledChange cannot be null.");
            }

            try
            {
                await _scheduledChangeService.AddAsync(scheduledChange);
                return Ok("Scheduled change added successfully.");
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
                var changes = await _scheduledChangeService.GetAllByUserIdAsync(userId);
                return Ok(changes);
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
