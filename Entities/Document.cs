namespace Mawared.Entities
{
    public class Document
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IncludeInEmployeeProfile {  get; set; } = false;
        public string Url { get; set; }
    }
}
