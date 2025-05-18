namespace Mawared.DTOs
{
    public class DepartmentUpdateDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? Category { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? ManagerId { get; set; }
        public Guid? ParentDepartmentId { get; set; }

    }
}