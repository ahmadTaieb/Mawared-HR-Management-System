namespace Mawared.Entities
{
    public class DocumentUser
    {
        public Guid Id { get; set; }
        public Guid DocumentTypeId { get; set; }
        public DocumentType? DocumentType { get; set; }
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public string Url { get; set; }
        //يدعم .doc، .docx، .xls، .xlsx، .csv، .pdf، image (max. 5MB) (max. 10 ملفات)
        public string Description { get; set; }
    }
}
