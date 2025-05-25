using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Employee;
using Mawared.Extensions;
using Mawared.Helpers;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers;

//[Authorize]
[Route("api/[controller]")]
[ApiController]
public class UsersController(IUnitOfWork unitOfWork, IMapper mapper ,IAppUserService _userService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetUsersAsync([FromQuery] UserParams userParams)
    {
        userParams.CurrentUsername = User.GetUsername();
        var users = await unitOfWork.UserRepository.GetMembersAsync(userParams);

        Response.AddPaginationHeader(users);

        return Ok(users);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] RegisterDto userDto)
    {
        try
        {
            var currentUserRole = User.IsInRole("Admin") ? "Admin" : (User.IsInRole("Moderator") ? "Moderator" : "Member");
            var id = await _userService.CreateAsync(userDto, currentUserRole);
            return Ok(id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{username}")]  // /api/users/2
    public async Task<ActionResult<AppUserResponseDto>> GetUserAsync(string username)
    {
        var currentUsername = User.GetUsername();
        var user = await unitOfWork.UserRepository.GetMemberAsync(username,
            isCurrentUser: currentUsername == username);

        if (user == null) return NotFound();

        return user;
    }

    [HttpPut]
    public async Task<ActionResult> UpdateUserAsync(MemberUpdateDto memberUpdateDto)
    {
        var user = await unitOfWork.UserRepository.GetUserByUsernameAsync(User.GetUsername());

        if (user == null) return BadRequest("Could not find user");

        mapper.Map(memberUpdateDto, user);

        if (await unitOfWork.Complete()) return NoContent();

        return BadRequest("Failed to update the user");
    }

    [HttpPut("{userId}/basic-info")]
    public async Task<IActionResult> UpdateBasicInfo(Guid userId, [FromBody] UpdateBasicInformationDto dto)
    {
        var result = await _userService.UpdateBasicInfoAsync(userId, dto);
        return result ? NoContent() : NotFound();
    }

    [HttpPut("{userId}/id-iqama")]
    public async Task<IActionResult> UpdateIdIqama(Guid userId, [FromForm] UpdateIdIqamaDto dto)
    {
        var result = await _userService.UpdateIdIqamaInfoAsync(userId, dto);
        return result ? NoContent() : NotFound();
    }

    [HttpPut("{userId}/address-saudi")]
    public async Task<IActionResult> UpdateAddressInSaudi(Guid userId, [FromForm] UpdateAddressInSaudiDto dto)
    {
        var result = await _userService.UpdateAddressInSaudiAsync(userId, dto);
        return result ? NoContent() : NotFound();
    }

    [HttpPut("{userId}/emergency-contact")]
    public async Task<IActionResult> UpdateEmergencyContact(Guid userId, [FromBody] UpdateEmergencyContactDto dto)
    {
        var result = await _userService.UpdateEmergencyContactAsync(userId, dto);
        return result ? NoContent() : NotFound();
    }
    [HttpPut("{userId}/passport")]
    public async Task<IActionResult> UpdatePassport(Guid userId, [FromForm] UpdatePassportDto dto)
    {
        var result = await _userService.UpdatePassportAsync(userId, dto);
        return result ? NoContent() : NotFound();
    }


    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        try
        {
            var result = await _userService.DeleteUserAsync(userId);
            return result ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Internal server error");
        }
    }
    [HttpGet("getEmployees/{companyId}")]
    public async Task<IActionResult> GetEmployeesByCompany(Guid companyId)
    {
        var res = await _userService.GetUsersByCompanyAsync(companyId);
        return Ok(res);
    }
    [HttpGet("getEmployee/{id}")]
    public async Task<IActionResult> GetEmployeeById(Guid id)
    {
        var res = await _userService.GetUserById(id);
        return Ok(res);
    }

}
