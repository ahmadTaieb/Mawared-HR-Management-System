using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Salary
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public List<SalaryComponent> Components { get; set; } = [];
        public decimal TotalAmount { get; set; }
        [Required]
        public string PayrollAdministrator { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
