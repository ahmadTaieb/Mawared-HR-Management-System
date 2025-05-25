namespace Mawared.DTOs.Salary
{
    public class SalaryCreateDto
    {
        public Guid AppUserId { get; set; }
        public List<SalaryComponentDto> Components { get; set; } = new();
        public string PayrollAdministrator { get; set; } = string.Empty;
    }
}
