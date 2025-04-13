namespace Mawared.DTOs
{
    public class DepartmentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public Guid CompanyId { get; set; }
        public Guid? ParentDepartmentId { get; set; }
        public Guid? ManagerId { get; set; }
    }

}
