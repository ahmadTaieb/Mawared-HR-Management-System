namespace Mawared.DTOs
{
    public class CreateLocationDto
    {
        public string Name { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? ManagerId { get; set; }
    }

}
