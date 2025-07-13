namespace Mawared.DTOs.Salary
{
    public class SalaryDto
    {
        public Guid Id { get; set; }
        public Guid AppUserId { get; set; }
        public List<SalaryComponentDto> Components { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string PayrollAdministrator { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
