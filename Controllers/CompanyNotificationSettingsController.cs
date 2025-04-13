using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/company-notification-settings")]
    public class CompanyNotificationSettingsController : BaseApiController
    {
        private readonly ICompanyNotificationSettingsService _service;

        public CompanyNotificationSettingsController(ICompanyNotificationSettingsService service)
        {
            _service = service;
        }

        [HttpGet("{companyId}")]
        public async Task<ActionResult<CompanyNotificationSettingsDto>> GetSettings(Guid companyId)
        {
            var settings = await _service.GetSettingsAsync(companyId);
            return settings != null ? Ok(settings) : NotFound();
        }

        [HttpPut("{companyId}")]
        public async Task<IActionResult> UpdateSettings(Guid companyId, CompanyNotificationSettingsDto settingsDto)
        {
            await _service.UpdateSettingsAsync(companyId, settingsDto);
            return NoContent();
        }
    }

}
