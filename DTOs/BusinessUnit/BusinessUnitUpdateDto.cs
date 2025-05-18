using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.BusinessUnit
{
    public class BusinessUnitUpdateDto
    {
        [Required]
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? Description { get; set; }
        public Guid? ManagerId { get; set; }
    }
}
