namespace Mawared.DTOs.AssetType
{
    public class AssetTypeDto
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public bool AllowEmployeesToRequest { get; set; }
    }
}
