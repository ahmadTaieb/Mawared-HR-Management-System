using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.CompanyPolicy
{
    public class PolicyRuleCreateDto
    {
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

    public class PolicyRuleDto
    {
        public Guid Id { get; set; }
        public string Condition { get; set; }
        public string Action { get; set; }
        public int Priority { get; set; }
        public string ErrorMessage { get; set; }
    }
}
