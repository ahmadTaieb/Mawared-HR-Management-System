using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Employee
{
    public class UpdateBasicInformationDto
    {
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? PersonalEmail { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Nationality is required")]
        [StringLength(100, ErrorMessage = "Nationality cannot exceed 100 characters")]
        public string Nationality { get; set; }

        [Required(ErrorMessage = "Religion is required")]
        [StringLength(50, ErrorMessage = "Religion cannot exceed 50 characters")]
        public string Religion { get; set; }

        [Required(ErrorMessage = "Marital status is required")]
        public MaritalStatus MaritalStatus { get; set; }

        [Required(ErrorMessage = "English full name is required")]
        [StringLength(150, ErrorMessage = "English full name cannot exceed 150 characters")]
        public string FullNameEn { get; set; }

        [Required(ErrorMessage = "Arabic full name is required")]
        [StringLength(150, ErrorMessage = "Arabic full name cannot exceed 150 characters")]
        public string FullNameAr { get; set; }
    }
}
