namespace Mawared.DTOs.Employee
{
    public class UpdatePassportDto
    {
        public string? PassportNumber { get; set; }
        public string? PassportIssuePlace { get; set; }
        public DateOnly? PassportIssueDate { get; set; }
        public DateOnly? PassportExpiryDate { get; set; }
        public IFormFile? PassportAttachment { get; set; } // PDF or Image
    }

}
