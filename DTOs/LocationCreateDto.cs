namespace Mawared.DTOs
{
    public class LocationCreateDto
    {
        public string? Name { get; set; }
        public Guid? ParentLocationId { get; set; }
        public Guid? ManagerId { get; set; }
    }
}
