namespace Mawared.Entities
{

    public class Location
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public Guid? ParentId { get; set; }
        public Location? Parent { get; set; }
        public ICollection<Location> Children { get; set; } = new List<Location>();

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser? Manager { get; set; }

        public int Level { get; set; } 
    }
}
    
