namespace Mawared.DTOs
{
    public class LocationDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int Level { get; set; }
        public Guid? ParentId { get; set; }
        public string? ManagerName { get; set; }
        //public ICollection<LocationDto>? SubLocations { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
