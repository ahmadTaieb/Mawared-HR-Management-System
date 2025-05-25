namespace Mawared.DTOs.DocumentType
{
    public class DocumentTypeCreateDto
    {
        public string NameAr
        {
            get; set;
        }
        public string NameEn { get; set; }
        public bool MustHaveExpiryDate { get; set; } = false;
    }
}
