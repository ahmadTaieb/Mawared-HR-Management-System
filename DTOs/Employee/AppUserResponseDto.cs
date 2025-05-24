using Mawared.Entities;

namespace Mawared.DTOs.Employee
{
    public class AppUserResponseDto
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string KnownAs { get; set; }
        public DateTime Created { get; set; }
        public DateTime LastActive { get; set; }
        public string? Gender { get; set; }
        public string? Introduction { get; set; }
        public string? Interests { get; set; }
        public string? LookingFor { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int SequentialNumber { get; set; }
        public Guid? CompanyId { get; set; }
        public string? PersonalEmail { get; set; }
        public string? Phone { get; set; }
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string FullNameEn { get; set; }
        public string FullNameAr { get; set; }
        public string Id_IqamaNumber { get; set; }
        public string? Id_IqamaIssuePlace { get; set; }
        public DateOnly? Id_IqamaIssueDate { get; set; }
        public DateOnly? Id_IqamaIssueExpiry { get; set; }
        public string? IqamaUrl { get; set; }
        public string? PassportNumber { get; set; }
        public string? PassportIssuePlace { get; set; }
        public DateOnly? PassportIssueDate { get; set; }
        public DateOnly? PassportExpiryDate { get; set; }
        public string? PassportFile { get; set; }
        public string? BuildingNumber { get; set; }
        public string? StreatName { get; set; }
        public string? District { get; set; }
        public string? PostalCode { get; set; }
        public string? ShortAddress { get; set; }
        public string? AddressAttachmentUrl { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactTelephone { get; set; }
        public string? EmergencyContactAddress { get; set; }
        public string? EmergencyContactRelationShip { get; set; }
    }
}
