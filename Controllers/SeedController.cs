using Mawared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mawared.Controllers
{
    // Controllers/SeedController.cs
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class SeedController : ControllerBase
    {
        private readonly IDataSeedService _dataSeedService;
        private readonly ILogger<SeedController> _logger;

        public SeedController(
            IDataSeedService dataSeedService,
            ILogger<SeedController> logger)
        {
            _dataSeedService = dataSeedService;
            _logger = logger;
        }

        [HttpPost("attendance-policies")]
        public async Task<IActionResult> SeedAttendancePolicies()
        {
            try
            {
                var companyId = Guid.Parse("5F04DD80-7110-49F8-B69F-C07C751EB83B");
                var adminUserId = Guid.Parse("018E18A4-FC97-4FEF-B60A-08DDAA059F28");

                await _dataSeedService.SeedAttendancePoliciesAsync(companyId, adminUserId);

                return Ok(new { Message = "Attendance policies seeded successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding attendance policies");
                return StatusCode(500, new { Message = "Error seeding attendance policies" });
            }
        }

        [HttpPost("all-policies")]
        public async Task<IActionResult> SeedAllPolicies()
        {
            try
            {
                var companyId = Guid.Parse("5F04DD80-7110-49F8-B69F-C07C751EB83B");
                var adminUserId = Guid.Parse("018E18A4-FC97-4FEF-B60A-08DDAA059F28");

                await _dataSeedService.SeedAllPoliciesAsync(companyId, adminUserId);

                return Ok(new { Message = "All policies seeded successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding all policies");
                return StatusCode(500, new { Message = "Error seeding all policies" });
            }
        }

        private Guid GetCurrentUserCompanyId()
        {
            return Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == "CompanyId")?.Value);
        }

        private Guid GetCurrentUserId()
        {
            return Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
        }
    }
}
