using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.BusinessUnit
{
    public class BusinessUnitCreateDto
    {
        [Required]
        public Guid CompanyId { get; set; }
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string? Description { get; set; }
        public Guid? ManagerId { get; set; }
       
    }

}
