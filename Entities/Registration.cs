using Mawared.Helpers.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Registration : ICompanyNamedEntity
    {
        public Guid Id { get; set; }
        [Required]
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        [Required]
        [MinLength(10)]
        [RegularExpression(@"^\d+$")]
        public string CommercialRegistrationNumber { get; set; }
        [Required]
        public string NameAr { get; set; }
        public string? NameEn { get; set; }
        [Required]
        public OrgType OrganizationType { get; set; }
        [Required]
        public int Prefix {  get; set; }
        [Required]
        public string OrgNoInMinistryOfLabour {  get; set; }
        [Required]
        public string GOSISubscriptionNumber { get; set; }

        public Guid? ParentRegistrationId { get; set; }
        public Registration? ParentRegistration { get; set; }
        public ICollection<Registration> SubRegistrations { get; set; } =[];
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
    public enum OrgType
    {
        Main
        ,Sub
    }
}
