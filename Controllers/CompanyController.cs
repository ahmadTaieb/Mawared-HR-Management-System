using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController(ICompanyService companyService) : BaseApiController
    {
        private readonly ICompanyService _companyService = companyService;

        [HttpPost("{id}/logo")]
        public async Task<IActionResult> UploadLogo(Guid id,[FromBody] IFormFile file)
        {
            if (file == null)
            {
                return BadRequest("file not found");
            }
            await _companyService.UploadLogoAsync(id, file);
            return NoContent(); 
        }

        [HttpDelete("{id}/logo")]
        public async Task<IActionResult> RemoveLogo(Guid id)
        {
            await _companyService.RemoveLogoAsync(id);
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompany(Guid id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            return company is null ? NotFound() : Ok(company);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompanys()
        {
            var companys = await _companyService.GetAllCompanysAsync();
            return Ok(companys);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyDto companyDto)
        {
            if (companyDto is null) return BadRequest("data that you send is empty");

            var createdCompany = await _companyService.CreateCompanyAsync(companyDto);
            return CreatedAtAction(nameof(GetCompany), new { id = createdCompany.AdminId }, createdCompany);
        }

        [HttpPut("general-Info{id}")]
        public async Task<IActionResult> UpdateGeneralInformation(Guid id, [FromBody] GeneralInformationDto companyDto)
        {
            if (companyDto is null) return BadRequest("data that you sent is empty");

            var updated = await _companyService.UpdateGeneralInformationAsync(id, companyDto);
            return updated ? NoContent() : NotFound();
        }

        [HttpPut("contact-Info/{id}")]
        public async Task<IActionResult> UpdateContactInformation(Guid id, [FromBody] ContactInformationDto companyDto)
        {
            if (companyDto is null) return BadRequest("data that you send is empty");

            var updated = await _companyService.UpdateContactInformationAsync(id, companyDto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            var deleted = await _companyService.DeleteCompanyAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
