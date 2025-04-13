namespace Mawared.Entities
{
    public class BusinessUnit
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Guid? ManagerId { get; set; }
        public AppUser Manager { get; set; }
    }

}
