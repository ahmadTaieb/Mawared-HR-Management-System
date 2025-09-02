using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class CompanyPolicy
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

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

        [Required]
        [StringLength(100)]
        public string AppliesTo { get; set; } = "All";

        public DateTime? EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Guid CreatedById { get; set; }

        public Guid? UpdatedById { get; set; }

        public bool IsActive { get; set; } = true;

        public IEnumerable<PolicyRule> PolicyRules { get; set; }
    }

    // (للسياسات المعقدة)
    public class PolicyRule
    {
        public Guid Id { get; set; }

        // العلاقة مع السياسة
        public Guid PolicyId { get; set; }
        public CompanyPolicy Policy { get; set; }

        // الشرط (مثال: "Duration > 3 days")
        [Required]
        [StringLength(500)]
        public string Condition { get; set; }

        [Required]
        [StringLength(500)]
        public string Action { get; set; }

        public int Priority { get; set; } = 0;

        [StringLength(500)]
        public string ErrorMessage { get; set; }
    }
}
