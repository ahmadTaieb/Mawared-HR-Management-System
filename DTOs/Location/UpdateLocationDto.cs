namespace Mawared.DTOs
{
    public class UpdateLocationDto
    {
        public string? NameAr { get; set; }
        public string? NameEn{ get; set; }

        public Guid? ManagerId { get; set; }
        public Guid? ParentId { get; set; }
    }

}
