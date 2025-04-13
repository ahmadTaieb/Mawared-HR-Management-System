using Mawared.Enum;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs;

public class RegisterDto
{
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    public required string Email { get; set; }

    [Required] public string? KnownAs { get; set; }
    [Required] public string? Gender { get; set; }
    [Required] public DateOnly? DateOfBirth { get; set; }
    [Required] public string? City { get; set; }
    [Required] public string? Country { get; set; }

    [Required]
    [StringLength(8, MinimumLength = 4)]
    public string Password { get; set; } = string.Empty;

    public UserRoleEnum UserRoleEnum { get; set; }
}