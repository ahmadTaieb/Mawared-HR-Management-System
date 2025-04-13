using Mawared.Entities;

namespace Mawared.DTOs
{
    public class RegistrationDto
    {
        public Guid? Id { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CommercialRegistrationNumber { get; set; }
        public string? CommercialRegistrationName { get; set; }
        public OrgType? OrganizationType { get; set; }
        public int? Prefix { get; set; }
        public string? OrgNoInMinistryOfLabour { get; set; }
        public string? GOSISubscriptionNumber { get; set; }

        public Guid? ParentRegistrationId { get; set; }
    }
}
