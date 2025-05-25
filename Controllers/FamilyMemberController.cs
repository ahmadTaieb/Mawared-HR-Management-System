using Mawared.DTOs.Employee;
using Microsoft.AspNetCore.Mvc;
using Mawared.Interfaces;
namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyMemberController : BaseApiController
    {
        private readonly IFamilyMemberService _familyMemberService;

        public FamilyMemberController(IFamilyMemberService familyMemberService)
        {
            _familyMemberService = familyMemberService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(Guid userId)
        {
            try
            {
                var members = await _familyMemberService.GetByUserIdAsync(userId);
                return Ok(members);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateFamilyMemberDto dto)
        {
            try
            {
                var result = await _familyMemberService.CreateAsync(dto);
                return Ok( result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFamilyMemberDto dto)
        {
            try
            {
                var result = await _familyMemberService.UpdateAsync(id, dto);
                return result ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _familyMemberService.DeleteAsync(id);
                return result ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
