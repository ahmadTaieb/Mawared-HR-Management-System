using Microsoft.AspNetCore.Identity;

namespace Mawared.Entities;

public class AppRole : IdentityRole<int>
{
    public ICollection<AppUserRole> UserRoles { get; set; } = [];
}
