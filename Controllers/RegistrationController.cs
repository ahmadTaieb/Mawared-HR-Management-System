using Mawared.DTOs;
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
        public async Task<ActionResult<IEnumerable<RegistrationDto>>> GetAll()
        {
            return Ok(await _registrationService.GetAllRegistrationsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RegistrationDto>> GetById(Guid id)
        {
            var registration = await _registrationService.GetRegistrationByIdAsync(id);
            if (registration == null) return NotFound();
            return Ok(registration);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegistrationDto registrationDto)
        {
            var success = await _registrationService.CreateRegistrationAsync(registrationDto);
            if (!success) return BadRequest("Failed to create registration.");
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, RegistrationDto registrationDto)
        {
            var success = await _registrationService.UpdateRegistrationAsync(id, registrationDto);
            if (!success) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _registrationService.DeleteRegistrationAsync(id);
            if (!success) return NotFound();
            return Ok();
        }
    }

}
