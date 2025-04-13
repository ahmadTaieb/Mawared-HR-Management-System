using Mawared.DTOs;

namespace Mawared.Interfaces.ServicesInterfaces;

public interface IUserService
{

    public Task<UserDto> Register(RegisterDto dto);

    public Task<UserDto> LogIn (LoginDto loginDto);


}
