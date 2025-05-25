using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class SalaryComponent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid SalaryId { get; set; }
        public Salary? Salary { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Precision(18, 2)]
        [Required]
        public decimal Amount { get; set; }
    }
}
