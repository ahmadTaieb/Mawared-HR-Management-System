using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs
{
    public class CompanyDto
    {
        
        [Required]
        public Guid AdminId { get; set; }
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string? LogoUrl { get; set; }
        public string? BrandNameAr { get; set; }
        public string? BrandNameEn { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public AreaDto Area { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }
        public string? AddressAr { get; set; }
        public string? AddressEn { get; set; }
        public string? PostCode { get; set; }
        public string ContantPerson { get; set; }
        public string CurrencyType { get; set; }
        public string? MedicalInsuranceProviders { get; set; }
        public string? WebSiteUrl { get; set; }
        public string? FaxNumber { get; set; }
    }
}
