namespace Mawared.DTOs.BusinessUnit
{
    public class BusinessUnitResponseDto
    {
        public Guid Id { get; set; }
        public Guid? CompanyId { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? Description { get; set; }
        public Guid? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
