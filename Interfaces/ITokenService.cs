using Mawared.Entities;

namespace Mawared.Interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(AppUser user);
}
