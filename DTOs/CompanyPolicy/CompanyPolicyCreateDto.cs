using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.CompanyPolicy
{
    public class CompanyPolicyCreateDto
    {
        [Required]
        [StringLength(50)]
        public string PolicyType { get; set; }

        [Required]
        [StringLength(100)]
        public string Key { get; set; }

        [Required]
        public string Value { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string AppliesTo { get; set; } = "All";

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }
}
