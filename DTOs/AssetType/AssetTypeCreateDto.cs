using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.AssetType
{
    public class AssetTypeCreateDto
    {
        [Required]
        public Guid CompanyId { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public bool AllowEmployeesToRequest { get; set; } = true;
    }
}
