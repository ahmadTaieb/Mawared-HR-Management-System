using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Asset
    {
        public Guid Id { get; set; }
        [Required]
        public Guid AssetTypeId { get; set; }

        public AssetType? AssetType { get; set; }
        [Required]
        public string NameAr {  get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string SerialNumber { get; set; }
        public string Brand { get; set; }
        public int? PurchaseCost {  get; set; }
        public DateOnly? PurchaseDate {  get; set; }
        public DateOnly? WarrantyEndDate { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }
        public AssetStatus? Status { get; set; }
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

    }
    public enum AssetStatus
    {
        Available = 1,
        Allocated = 2,
        Damaged = 3,
        InRepair = 4,
        Archived = 5,
    }
}
