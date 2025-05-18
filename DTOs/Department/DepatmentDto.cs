namespace Mawared.DTOs
{
    public class DepartmentDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Category { get; set; }
        public Guid CompanyId { get; set; }
        public Guid? ParentDepartmentId { get; set; }
        public string? ParentDepartmentName { get; set; }
        public Guid? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public int SubDepartmentsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

}
