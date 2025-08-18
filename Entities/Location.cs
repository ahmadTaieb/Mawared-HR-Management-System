using Mawared.Helpers.Interfaces;

namespace Mawared.Entities
{

    public class Location : ICompanyNamedEntity
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid? ParentId { get; set; }
        public Location? Parent { get; set; }
        public ICollection<Location> SubLocations { get; set; } = [];

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser? Manager { get; set; }
        /* 
        Summary: 
                cannot add loction in level more than 3
         */
        public int Level { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<AppUser> Employees { get; set; } = [];

    }
}
    
