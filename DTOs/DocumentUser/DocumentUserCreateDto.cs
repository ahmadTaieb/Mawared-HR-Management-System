namespace Mawared.DTOs.DocumentUser
{
    public class DocumentUserCreateDto
    {
        public Guid DocumentTypeId { get; set; }
        public Guid AppUserId { get; set; }
        public string Description { get; set; }
        public IFormFile File { get; set; }
    }
}
