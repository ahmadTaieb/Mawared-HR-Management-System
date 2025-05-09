namespace Mawared.DTOs
{
    public class CreateLocationDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid CompanyId { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? ManagerId { get; set; }
    }
}
