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
            if (companyDto is null) return BadRequest("Invalid data");

            var createdCompany = await _companyService.CreateCompanyAsync(companyDto);
            return CreatedAtAction(nameof(GetCompany), new { id = createdCompany.AdminId }, createdCompany);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] CompanyDto companyDto)
        {
            if (companyDto is null) return BadRequest("Invalid data");

            var updated = await _companyService.UpdateCompanyAsync(id, companyDto);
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
