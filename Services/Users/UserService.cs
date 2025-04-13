using AutoMapper;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Errors;
using Mawared.Interfaces;
using Mawared.Interfaces.ServicesInterfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Authentication;

namespace Mawared.Services.Users;

public class UserService(ITokenService tokenService, UserManager<AppUser> userManager, IMapper mapper) : IUserService
{

    public async Task<UserDto> Register(RegisterDto dto)
    {

        if (await _userNameExistsAsync(dto.Username))
        {
            throw new ApiException(
            400,
            "Invalid register credentials.",
            "Username already exists.");

        }

        if (await _emailExistsAsync(dto.Email))
        {
            throw new ApiException(
             400,
            "Invalid register credentials.",
            "Email already exists.");


        }

        var user = mapper.Map<AppUser>(dto);

        user.UserName = dto.Username.ToLower();

        var result = await userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errorMessages = string.Join("; ", result.Errors.Select(e => e.Description));

            throw new ApiException(
                 400,
                "User creation failed.",
                errorMessages
            );
        }

        if (dto.UserRoleEnum == Enum.UserRoleEnum.Admin)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
        else if (dto.UserRoleEnum == Enum.UserRoleEnum.Employee)
        {
            await userManager.AddToRoleAsync(user, "Employee");
        }
        else if (dto.UserRoleEnum == Enum.UserRoleEnum.HRManger)
        {
            await userManager.AddToRoleAsync(user, "HRManger");
        }

        return new UserDto
        {
            Email = user.Email,
            Username = user.UserName,
            Token = await tokenService.CreateTokenAsync(user),
            KnownAs = user.KnownAs,
            Gender = user.Gender
        };



    }


    public async Task<UserDto> LogIn(LoginDto loginDto)
    {
        var user = await userManager.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == loginDto.Email.ToUpper());


        if (user == null)
        {
            throw new ApiException( 401,"Invalid login credentials.","Email or password is incorrect.");
        }
        var isPasswordValid = await userManager.CheckPasswordAsync(user, loginDto.Password);

        if (!isPasswordValid)
        {
            throw new ApiException(401, "Invalid login credentials.", "Email or password is incorrect.");
        }
    

        return new UserDto
        {
            Username = user.UserName,
            Email =user.Email,
            KnownAs = user.KnownAs,
            Token = await tokenService.CreateTokenAsync(user),
            Gender = user.Gender
        };
    }




    #region Private
    private async Task<bool> _userNameExistsAsync(string username)
{
    return await userManager.Users.AnyAsync(x => x.NormalizedUserName == username.ToUpper());
}

private async Task<bool> _emailExistsAsync(string email)
{
    return await userManager.Users.AnyAsync(x => x.NormalizedEmail == email.ToUpper());
}

 
    #endregion
}
