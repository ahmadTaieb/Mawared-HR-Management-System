using Mawared.DTOs.Leaves;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ILogger<LeaveController> _logger;
        private readonly IAppUserService _userService;

        public LeaveController(ILeaveService leaveService, ILogger<LeaveController> logger, IAppUserService userService)
        {
            _leaveService = leaveService;
            _logger = logger;
            _userService = userService;
        }

        private Guid GetEmployeeIdFromToken()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("User not authorized.");
            return Guid.Parse(userId);
        }

        #region Employee Endpoints

        [HttpPost("request")]
        public async Task<IActionResult> CreateRequest([FromBody] LeaveRequestCreateDto dto)
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _leaveService.CreateAsync(employeeId, dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating leave request");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPut("request/{id:guid}")]
        public async Task<IActionResult> UpdateRequest(Guid id, [FromBody] LeaveRequestUpdateDto dto)
        {
            try
            {
                var result = await _leaveService.UpdateAsync(id, dto);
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
                _logger.LogError(ex, "Error updating leave request {LeaveId}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpDelete("request/{id:guid}")]
        public async Task<IActionResult> CancelRequest(Guid id)
        {
            try
            {
                var success = await _leaveService.CancelAsync(id);
                if (!success) return NotFound(new { Message = "Leave request not found or already processed" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling leave request {LeaveId}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _leaveService.GetByEmployeeIdAsync(employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave requests for employee");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("balance")]
        public async Task<IActionResult> GetMyBalance()
        {
            try
            {
                var employeeId = GetEmployeeIdFromToken();
                var result = await _leaveService.GetBalanceAsync(employeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave balance for employee");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        #endregion

        #region Manager Endpoints

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost("approve/{id:guid}")]
        public async Task<IActionResult> Approve(Guid id, [FromBody] LeaveApprovalDto dto)
        {
            try
            {
                var approverId = GetEmployeeIdFromToken();
                var result = await _leaveService.ApproveAsync(id, approverId, dto);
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
                _logger.LogError(ex, "Error approving leave request {LeaveId}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost("reject/{id:guid}")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] LeaveRejectionDto dto)
        {
            try
            {
                var approverId = GetEmployeeIdFromToken();
                var result = await _leaveService.RejectAsync(id, approverId, dto);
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
                _logger.LogError(ex, "Error rejecting leave request {LeaveId}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] LeaveFilterDto filter)
        {
            try
            {
                var result = await _leaveService.GetWithFiltersAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave requests with filters");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet("company")]
        public async Task<IActionResult> GetCompanyRequests( [FromQuery] LeaveFilterDto filter)
        {
            try
            {
                var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(Id))
                    throw new UnauthorizedAccessException("User not authorized.");
                var userId = Guid.Parse(Id);

                var user = await _userService.GetUserById(userId);

                var result = await _leaveService.GetCompanyRequestsAsync(user.CompanyId??userId, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave requests for company ");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet("report")]
        public async Task<IActionResult> GetReport([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] Guid employeeId)
        {
            try
            {
                var result = await _leaveService.GetReportAsync(employeeId, from, to);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting leave report for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPut("balance/{employeeId:guid}")]
        public async Task<IActionResult> UpdateBalance(Guid employeeId, [FromBody] LeaveBalanceUpdateDto dto)
        {
            try
            {
                var result = await _leaveService.UpdateBalanceAsync(employeeId, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating leave balance for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost("balances/generate")]
        public async Task<IActionResult> GenerateBalances()
        {
            try
            {
                var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(Id))
                    throw new UnauthorizedAccessException("User not authorized.");
                var userId = Guid.Parse(Id);

                var user = await _userService.GetUserById(userId);

                var result = await _leaveService.GenerateBalancesAsync(user.CompanyId??userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating leave balances for company ");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


        #endregion
    }
}
