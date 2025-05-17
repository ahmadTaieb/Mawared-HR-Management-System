namespace Mawared.DTOs.Document
{
    public class DocumentCreateDto
    {
        public Guid CompanyId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool? IncludeInEmployeeProfile { get; set; }
        public IFormFile? File { get; set; }
    }
}
