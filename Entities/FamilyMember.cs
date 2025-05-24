using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Mawared.Entities
{
    public class FamilyMember
    {
        [Required] 

        public Guid Id { get; set; }
        [Required]
        public string NameEn {  get; set; }
        public string? NameAr { get; set; }
        [Required]
        public Gender Gender { get; set; }
        [Required]
        public string RelationShip { get; set; }
        public string? Nationality { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        [Required]
        public int Documentnumber { get; set; }
        public string? PassportNumber { get; set; }
        public DateOnly? PassportExpiryDate { get; set; }
        public DateOnly? MedicalInsuranceExpiryDate { get; set; }
        public int InsuranceNumber { get; set; }


        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
