using Mawared.Helpers.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Department : ICompanyNamedEntity
    {
        public Guid Id { get; set; }
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public Guid? ParentDepartmentId {  get; set; }
        public Department? ParentDepartment { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser? Manager { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Department> SubDepartments { get; set; } =[];
        public ICollection<AppUser> Employees { get; set; } =[];


    }
}
