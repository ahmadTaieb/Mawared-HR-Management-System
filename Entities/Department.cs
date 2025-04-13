namespace Mawared.Entities
{
    public class Department
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public Guid? CompanyId { get; set; }
        public Company Company { get; set; }

        public Guid? ParentDepartmentId {  get; set; }
        public Department ParentDepartment { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser Manager { get; set; }

        public ICollection<Department> SubDepartments { get; set; } = new List<Department>();

    }
}
