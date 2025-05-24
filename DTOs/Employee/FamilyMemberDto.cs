using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Employee
{
    public class FamilyMemberDto
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "English name is required")]
        public string NameEn { get; set; }

        public string? NameAr { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Relationship is required")]
        public string Relationship { get; set; }

        public string? Nationality { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Document number is required")]
        public int DocumentNumber { get; set; }

        public string? PassportNumber { get; set; }
        public DateOnly? PassportExpiryDate { get; set; }
        public DateOnly? MedicalInsuranceExpiryDate { get; set; }
        public int InsuranceNumber { get; set; }

        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
