namespace Mawared.DTOs
{
    public class LocationCreateDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid CompanyId { get; set; }
        public Guid? ParentLocationId { get; set; }
        public Guid? ManagerId { get; set; }
    }
}
