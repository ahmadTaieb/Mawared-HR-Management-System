namespace Mawared.DTOs
{
    public class CompanyDto
    {
        public Guid AdminId { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string BrandName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        //public string AddressLine1 { get; set; }
        //public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Street { get; set; }
        public string PostCode { get; set; }
        public string CurrencyType { get; set; }
        public string MedicalInsuranceProviders { get; set; }
        public string WebSiteUrl { get; set; }
    }
}
