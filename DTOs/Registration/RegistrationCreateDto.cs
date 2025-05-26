using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Registration
{
    public class RegistrationCreateDto
    {
        
        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        [MinLength(10)]
        [RegularExpression(@"^\d+$")]
        public string CommercialRegistrationNumber { get; set; }
        [Required]
        public string NameAr { get; set; }
        public string? NameEn { get; set; }
        [Required]
        public OrgType OrganizationType { get; set; }
        [Required]
        public int Prefix { get; set; }
        [Required]
        public string OrgNoInMinistryOfLabour { get; set; }
        [Required]
        public string GOSISubscriptionNumber { get; set; }

        public Guid? ParentRegistrationId { get; set; }

    }
}
