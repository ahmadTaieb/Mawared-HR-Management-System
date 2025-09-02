using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.CompanyPolicy
{
    public class CompanyPolicyUpdateDto
    {
        [StringLength(500)]
        public string Description { get; set; }

        public string Value { get; set; }

        [StringLength(100)]
        public string AppliesTo { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public bool? IsActive { get; set; }
    }
}
