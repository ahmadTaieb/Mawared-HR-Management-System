using Mawared.Entities;

namespace Mawared.DTOs.Asset
{
    public class AssetUpdateDto
    {
        public Guid Id { get; set; }
        public Guid? AssetTypeId { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? SerialNumber { get; set; }
        public string? Brand { get; set; }
        public int? PurchaseCost { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public DateOnly? WarrantyEndDate { get; set; }
        public string? Description { get; set; }
        public IFormFile? File { get; set; }
        public AssetStatus? Status { get; set; }
        public Guid? AppUserId { get; set; }
    }
}
