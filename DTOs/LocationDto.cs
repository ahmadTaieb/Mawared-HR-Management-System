namespace Mawared.DTOs
{
    public class LocationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public Guid? ParentLocationId { get; set; }
        public string? ManagerName { get; set; }
        public List<LocationDto> SubLocations { get; set; } = new();
    }
}
