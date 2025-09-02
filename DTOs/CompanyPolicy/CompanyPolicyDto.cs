namespace Mawared.DTOs.CompanyPolicy
{
    public class CompanyPolicyDto
    {
        public Guid Id { get; set; }
        public string PolicyType { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string AppliesTo { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public IEnumerable<PolicyRuleDto> PolicyRules { get; set; }
    }
}
