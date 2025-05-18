using Mawared.DTOs.Registration;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegistrationsController : BaseApiController
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistrationDetailsDto>>> GetAllAsync(Guid CompanyId)
        {
            try
            {
                return Ok(await _registrationService.GetRegistrationsByCompanyIdAsync(CompanyId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RegistrationDetailsDto>> GetByIdAsync(Guid id)
        {
            var registration = await _registrationService.GetRegistrationByIdAsync(id);
            if (registration == null) return NotFound();
            return Ok(registration);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(RegistrationCreateDto registrationDto)
        {
            try
            {
                var registrationId = await _registrationService.CreateRegistrationAsync(registrationDto);
                return Ok(registrationId);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpPut]
        public async Task<IActionResult> UpdateAsync( RegistrationUpdateDto registrationDto)
        {
            var success = await _registrationService.UpdateRegistrationAsync( registrationDto);
            if (!success) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var success = await _registrationService.DeleteRegistrationAsync(id);
            if (!success) return NotFound();
            return Ok();
        }
    }

}
