using Mawared.DTOs;
using Mawared.DTOs.Attenance;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(
            IAttendanceService attendanceService,
            ILogger<AttendanceController> logger)
        {
            _attendanceService = attendanceService;
            _logger = logger;
        }

        private Guid GetEmployeeIdFromToken()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Employee ID not found in token");

            return Guid.Parse(userId);
        }

        [HttpPost("checkin")]
        public async Task<IActionResult> CheckIn([FromBody] AttendanceCreateDto dto)
        {
            try
            {
                dto.EmployeeId = GetEmployeeIdFromToken(); // ناخذ من التوكين
                var result = await _attendanceService.CheckInAsync(dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during check-in");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


        [HttpPost("checkout/{attendanceId}")]
        public async Task<IActionResult> CheckOut(Guid attendanceId, [FromBody] AttendanceUpdateDto dto)
        {
            try
            {
                var result = await _attendanceService.CheckOutAsync(attendanceId, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during check-out");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _attendanceService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendance by ID: {Id}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(Guid employeeId)
        {
            try
            {
                var result = await _attendanceService.GetByEmployeeIdAsync(employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendances for employee: {EmployeeId}", employeeId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("filters")]
        public async Task<IActionResult> GetWithFilters([FromQuery] AttendanceFilterDto filter)
        {
            try
            {
                var result = await _attendanceService.GetWithFiltersAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendances with filters");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("filters-for-user")]
        [Authorize]
        public async Task<IActionResult> GetWithFiltersForUser([FromQuery] AttendanceFilterDto filter)
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                filter.EmployeeId = employeeId;
                var result = await _attendanceService.GetWithFiltersAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendances with filters");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("today")]
        public async Task<IActionResult> GetTodayAttendance()
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _attendanceService.GetTodayAttendanceAsync(employeeId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting today's attendance");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _attendanceService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attendance: {Id}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("checkin-status")]
        public async Task<IActionResult> HasCheckedInToday()
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _attendanceService.HasCheckedInTodayAsync(employeeId);
                return Ok(new { HasCheckedIn = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking check-in status");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("checkout-status")]
        public async Task<IActionResult> HasCheckedOutToday()
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _attendanceService.HasCheckedOutTodayAsync(employeeId);
                return Ok(new { HasCheckedOut = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking check-out status");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPost("breakin/{attendanceId}")]
        public async Task<IActionResult> BreakIn(Guid attendanceId, [FromBody] BreakDto dto)
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();

                var attendance = await _attendanceService.GetByIdAsync(attendanceId);
                if (attendance.EmployeeId != employeeId)
                    return Forbid("You cannot add break for another employee.");

                var result = await _attendanceService.BreakInAsync(attendanceId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during break-in");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
        [HttpPost("breakout/{attendanceId}")]
        public async Task<IActionResult> BreakOut(Guid attendanceId, [FromBody] BreakDto dto)
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();

                var attendance = await _attendanceService.GetByIdAsync(attendanceId);
                if (attendance.EmployeeId != employeeId)
                    return Forbid("You cannot end break for another employee.");

                var result = await _attendanceService.BreakOutAsync(attendanceId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during break-out");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


    }
}
