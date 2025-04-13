using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Errors;
using Mawared.Interfaces;
using Mawared.Interfaces.ServicesInterfaces;
using Mawared.Services.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Controllers;

public class AccountController(
    IUserService userService
     ) : BaseApiController
{

    [HttpPost("register")] // account/register
    public async Task<ActionResult<UserDto>> RegisterAsync(RegisterDto registerDto)
    {
        try
        {
            UserDto response = await userService.Register(registerDto);
            return Ok(response);

        }
        catch (ApiException ex)
        {

            return StatusCode(ex.StatusCode, new
            {
                statusCode = ex.StatusCode,
                message = ex.Message,
                details = ex.Details
            });

        }
        catch (Exception ex)
        {
            ApiException exception = new(500, ex.Message, null);
            return StatusCode(500, exception);

        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> LoginAsync(LoginDto loginDto)
    {
        try
        {
            UserDto response = await userService.LogIn(loginDto);
            return Ok(response);

        }
        catch (ApiException ex)
        {

            return StatusCode(ex.StatusCode, new
            {
                statusCode = ex.StatusCode,
                message = ex.Message,
                details = ex.Details
            });

        }
        catch (Exception ex)
        {
            ApiException exception = new(500, ex.Message, null);
            return StatusCode(500, exception);

        }
    }

    
}

