using Mawared.DTOs.Area;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs
{
    public class CompanyDto
    {
        
        
        public Guid? AdminId { get; set; }
        [Required]
        [StringLength(100)]
        public string NameAr { get; set; }
        [Required]
        [StringLength(100)]
        public string NameEn { get; set; }
        public string? BrandNameAr { get; set; }
        public string? BrandNameEn { get; set; }
        public string ContactNumber { get; set; }
        
        [Required]
        public AreaDto Area { get; set; }
        [RegularExpression(@"^\d{5}(?:[-\s]\d{4})?$")]
        public string? PostCode { get; set; }
        [Required]
        public string ContantPerson { get; set; }
        [Required]
        public string CurrencyType { get; set; }
        public string? MedicalInsuranceProviders { get; set; }
        [Url]
        public string? WebSiteUrl { get; set; }
        [Phone]
        public string? FaxNumber { get; set; }
        [EmailAddress]
        public string? AdminEmail { get; set; }
    }
}
