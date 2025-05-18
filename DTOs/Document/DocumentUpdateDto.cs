namespace Mawared.DTOs.Document
{
    public class DocumentUpdateDto
    {
        
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool? IncludeInEmployeeProfile { get; set; } 
        public IFormFile? File { get; set; }
    }
}
