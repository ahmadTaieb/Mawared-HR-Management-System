using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Asset
{
    public class AssetCreateDto
    {
        [Required]
        public Guid AssetTypeId { get; set; }
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string SerialNumber { get; set; }
        public string Brand { get; set; }
        public int? PurchaseCost { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public DateOnly? WarrantyEndDate { get; set; }
        public string? Description { get; set; }
        public IFormFile? File { get; set; }
        [Required]
        public Guid AppUserId { get; set; }
    }
}
