using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Company
    {

        public Guid Id { get; set; }
        public Guid AdminId { get; set; }
        public AppUser Admin { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string? LogoUrl { get; set; }
        public string? BrandNameEn { get; set; }
        public string? BrandNameAr {  get; set; }
        public Guid AreaId { get; set; }
        public Area Area {  get; set; }
        public string ContactNumber { get; set; }
        public string AdminEmail { get; set; }
        public string? PO_box { get; set; }
        public string CurrencyType { get; set; }
        public string? MedicalInsuranceProviders { get; set; }
        public string? WebSiteUrl { get; set; }
        public string? FaxNumber { get; set; }
        public string? PostalCode { get; set; }
        public int LastEmployeeNumber { get; set; }
        public CompanyNotificationSettings NotificationSettings { get; set; }
        public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual ICollection<BusinessUnit> BusinessUnits { get; set; } = new List<BusinessUnit>();
        public virtual ICollection<CompanyPolicy> CompanyPolicies { get; set; } = [];


    }
}
