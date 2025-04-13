using System;

namespace Mawared.Entities
{
    public class Registration
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public string CommercialRegistrationNumber { get; set; }
        public string CommercialRegistrationName { get; set; }
        public OrgType OrganizationType { get; set; }
        public int Prefix {  get; set; }
        public string OrgNoInMinistryOfLabour {  get; set; }
        public string GOSISubscriptionNumber { get; set; }

        public Guid? ParentRegistrationId { get; set; }
        public Registration ParentRegistration { get; set; }
        public ICollection<Registration> SubRegistrations { get; set; } = new List<Registration>();

    }
    public enum OrgType
    {
        Main
        ,Sub
    }
}
