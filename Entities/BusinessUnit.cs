using Mawared.Helpers.Interfaces;

namespace Mawared.Entities
{
    public class BusinessUnit : ICompanyNamedEntity
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }

        public string? Description { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser Manager { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

}
