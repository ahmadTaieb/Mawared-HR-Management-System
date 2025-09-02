using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities;

public class AppUser : IdentityUser<Guid>
{
    public DateOnly DateOfBirth { get; set; }
    public required string KnownAs { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime LastActive { get; set; } = DateTime.UtcNow;
    public required string Gender { get; set; }
    public string? Introduction { get; set; }
    public string? Interests { get; set; }
    public string? LookingFor { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public ICollection<AppUserRole> UserRoles { get; set; } = [];
    public int SequentialNumber { get; set; }
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    //Basic information  
    [EmailAddress]
    public string? PersonalEmail { get; set; }
    [Phone]
    public string? Phone { get; set; }
    public string Nationality { get; set; }
    public string Religion { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    [Required]
    public string FullNameEn { get; set; }
    [Required]
    public string FullNameAr { get; set; }
    //properity : Email 'optional
    //properity : DateOfBirth 'optional
    //properity : Gender 'optional

    //Id and Iqama Information
    [Required]
    [MinLength(9)]
    public string Id_IqamaNumber { get; set; }
    public string? Id_IqamaIssuePlace {get; set ;}
    public DateOnly? Id_IqamaIssueDate { get; set; }
    public DateOnly? Id_IqamaIssueExpiry { get; set; }
    public string? IqamaUrl { get; set; }
    //Passport information
    public string? PassportNumber { get; set; }
    public string? PassportIssuePlace { get; set; }
    public DateOnly? PassportIssueDate { get; set; }
    public DateOnly? PassportExpiryDate { get; set; }
    public string? PassportFile { get; set; }
    //Address in Saudi
    public string? BuildingNumber { get; set; }
    public string? StreatName { get;set; }
    public string? District {  get; set; }
    //proparity : 'city
    public string? PostalCode {  get; set; }
    public string? ShortAddress { get; set; }
    public string? AddressAttachmentUrl { get; set; }
    //Emergency Contact
    public string? EmergencyContactName {  get; set; }
    public string? EmergencyContactTelephone { get; set; }
    public string? EmergencyContactAddress { get; set; }
    public string? EmergencyContactRelationShip { get; set; }

    public ICollection<FamilyMember> FamilyMembers { get; set; } = [];
    public ICollection<Education> Educations { get; set; } = [];

    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? LocationId { get; set; }
    public Location? Location { get; set; }

    public ICollection<Department> ManagedDepartments { get; set; } =[];


    public Guid? BusinessUnitId { get; set; }
    public BusinessUnit? BusinessUnit { get; set; }

    public Guid JobTitleId { get; set; }
    public Guid? GroupId { get; set; }

    public string? GradeAr {  get; set; }
    public string? GradeEn { get; set; }

    public Guid? LineManagerId { get; set; }
    public AppUser? LineManager { get; set; }

    public EmploymentType EmploymentType { get; set; }
    public string? IqamaProfession {  get; set; }

    public ICollection<Contract> Contracts { get; set; } = [];
    public ICollection<ScheduledChange> ScheduledChanges { get; set; } = [];
    public ICollection<PreviousRecord> PreviousRecords { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
    public ICollection<Attendance> Attendances { get; set; } = [];


}
public enum Gender
{
    Male,
    Female
}
public enum MaritalStatus
{
    Single ,
    Married , 
    Divorced
}
public enum EmploymentType
{
    Remote,
    Tamheer ,
    FullTime,
    PartTime,
    Ajeer,
    Other,
    DomesticLabor,
}

