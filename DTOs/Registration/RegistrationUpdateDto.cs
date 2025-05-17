using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Registration
{
    public class RegistrationUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [MinLength(10)]
        [RegularExpression(@"^\d+$")]
        public string? CommercialRegistrationNumber { get; set; }

        public string? CommercialRegistrationNameAr { get; set; }
        public string? CommercialRegistrationNameEn { get; set; }
        public OrgType? OrganizationType { get; set; }

        public int? Prefix { get; set; }

        public string? OrgNoInMinistryOfLabour { get; set; }

        public string? GOSISubscriptionNumber { get; set; }

        public Guid? ParentRegistrationId { get; set; }
    }
}
