namespace Mawared.DTOs.DocumentUser
{
    public class DocumentUserDto
    {
        public Guid Id { get; set; }
        public Guid DocumentTypeId { get; set; }
        public Guid AppUserId { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
    }
}
