using Microsoft.AspNetCore.Identity;

namespace Mawared.Entities;

public class AppRole : IdentityRole<Guid>
{
    public ICollection<AppUserRole> UserRoles { get; set; } = [];
}
