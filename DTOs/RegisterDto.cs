using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs;

public class RegisterDto
{
    // Account Information
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3-50 characters")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(8, MinimumLength = 4, ErrorMessage = "Password must be 4-8 characters")]
    public string Password { get; set; } = string.Empty;

    // Basic Information
    [Required(ErrorMessage = "KnownAs is required")]
    public string KnownAs { get; set; } = string.Empty;

    [Required(ErrorMessage = "Gender is required")]
    public string Gender { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    public DateOnly DateOfBirth { get; set; }

    [Required(ErrorMessage = "City is required")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    public string Country { get; set; } = string.Empty;

    // Personal Information
    [EmailAddress(ErrorMessage = "Invalid personal email format")]
    public string? PersonalEmail { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Nationality is required")]
    public string Nationality { get; set; } = string.Empty;

    [Required(ErrorMessage = "Religion is required")]
    public string Religion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marital status is required")]
    public MaritalStatus MaritalStatus { get; set; }

    [Required(ErrorMessage = "English full name is required")]
    public string FullNameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Arabic full name is required")]
    public string FullNameAr { get; set; } = string.Empty;

    // ID/Iqama Information
    [Required(ErrorMessage = "ID/Iqama number is required")]
    [MinLength(9, ErrorMessage = "ID/Iqama must be at least 9 digits")]
    public string Id_IqamaNumber { get; set; } = string.Empty;

    public string? Id_IqamaIssuePlace { get; set; }
    public DateOnly? Id_IqamaIssueDate { get; set; }
    public DateOnly? Id_IqamaIssueExpiry { get; set; }
    public IFormFile? IqamaFile { get; set; }

    // Passport Information
    public string? PassportNumber { get; set; }
    public string? PassportIssuePlace { get; set; }
    public DateOnly? PassportIssueDate { get; set; }
    public DateOnly? PassportExpiryDate { get; set; }
    public IFormFile? PassportFile { get; set; }

    // Address Information
    public string? BuildingNumber { get; set; }
    public string? StreatName { get; set; }
    public string? District { get; set; }
    public string? PostalCode { get; set; }
    public string? ShortAddress { get; set; }
    public IFormFile? AddressAttachment { get; set; }

    // Emergency Contact
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactTelephone { get; set; }
    public string? EmergencyContactAddress { get; set; }
    public string? EmergencyContactRelationShip { get; set; }

    // Additional Information
    public string? Introduction { get; set; }
    public string? Interests { get; set; }
    public string? LookingFor { get; set; }

    // System Properties
    public int SequentialNumber { get; set; }
    public Guid? CompanyId { get; set; }
}