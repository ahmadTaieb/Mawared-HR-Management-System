using Mawared.Entities;

namespace Mawared.DTOs.Company
{
    public class CompanyResponseDto
    {
        public Guid Id { get; set; }
        public Guid AdminId { get; set; }
        public string AdminName { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string? LogoUrl { get; set; }
        public string? BrandNameEn { get; set; }
        public string? BrandNameAr { get; set; }
        public Guid AreaId { get; set; }
        public Mawared.Entities.Area Area { get; set; }
        public string ContactNumber { get; set; }
        public string AdminEmail { get; set; }
        public string? PO_box { get; set; }
        public string CurrencyType { get; set; }
        public string? MedicalInsuranceProviders { get; set; }
        public string? WebSiteUrl { get; set; }
        public string? FaxNumber { get; set; }
        public string? PostalCode { get; set; }
    }
}
