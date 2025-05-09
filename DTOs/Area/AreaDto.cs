using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Area
{
    public class AreaDto
    {
        [Required]
        [StringLength(50)]
        public string Country { get; set; }
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        [Required]
        [StringLength(50)]
        public string Region { get; set; }
        [StringLength(50)]
        public string? AddressEn { get; set; }
        [StringLength(50)]
        public string? AddressAr { get; set; }
    }
}
