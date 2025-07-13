namespace Mawared.DTOs.Salary
{
    public class SalaryComponentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
