namespace Mawared.Entities
{
    public class DocumentType
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool MustHaveExpiryDate { get; set; }
    }
}
