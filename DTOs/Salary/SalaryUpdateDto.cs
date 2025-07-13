namespace Mawared.DTOs.Salary
{
    public class SalaryUpdateDto
    {
        public List<SalaryComponentDto> Components { get; set; } = new();
        public string PayrollAdministrator { get; set; } = string.Empty;
    }

}
