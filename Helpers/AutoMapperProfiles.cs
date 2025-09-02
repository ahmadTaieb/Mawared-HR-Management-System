using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Area;
using Mawared.DTOs.Asset;
using Mawared.DTOs.AssetType;
using Mawared.DTOs.Attenance;
using Mawared.DTOs.BusinessUnit;
using Mawared.DTOs.Company;
using Mawared.DTOs.Document;
using Mawared.DTOs.DocumentUser;
using Mawared.DTOs.Employee;
using Mawared.DTOs.Employee.Contracts;
using Mawared.DTOs.Leaves;
using Mawared.DTOs.Registration;
using Mawared.DTOs.Transaction;
using Mawared.Entities;
using Mawared.Extensions;

namespace Mawared.Helpers;


public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<AppUser, MemberDto>()
        .ForMember(d => d.Age, o => o.MapFrom(s => s.DateOfBirth.CalculateAge()));

        CreateMap<MemberUpdateDto, AppUser>();

        CreateMap<RegisterDto, AppUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
        srcMember != null));

        CreateMap<UpdateBasicInformationDto, AppUser>();
        CreateMap<UpdateIdIqamaDto, AppUser>().ForMember(dest => dest.IqamaUrl, opt => opt.Ignore());
        CreateMap<UpdateAddressInSaudiDto, AppUser>().ForMember(dest => dest.AddressAttachmentUrl, opt => opt.Ignore());
        CreateMap<UpdateEmergencyContactDto, AppUser>();

        CreateMap<AppUserResponseDto, AppUser>().ReverseMap();

        CreateMap<CompanyResponseDto, Company>().ReverseMap()
            .ForMember(dest => dest.AdminName,
                opt => opt.MapFrom(src => src.Admin != null ?
                    src.Admin.UserName ?? src.Admin.UserName : null));

        CreateMap<GeneralInformationDto, Company>().ReverseMap();

        CreateMap<ContactInformationDto, Company>().ReverseMap();

        CreateMap<Area, AreaDto>();

        CreateMap<CompanyDto, Company>()
            .ForMember(dest => dest.Area, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<DocumentDto, Document>()
            .ReverseMap();

        
        CreateMap<DocumentCreateDto, Document>()
            .ReverseMap();

        CreateMap<DepartmentCreateDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ReverseMap();

        CreateMap<DepartmentDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.SubDepartments, opt => opt.Ignore()) 
            .ForMember(dest => dest.ParentDepartment, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<DepartmentUpdateDto, Department>().ReverseMap();

        CreateMap<BusinessUnit,BusinessUnitCreateDto>().ReverseMap();

        CreateMap<BusinessUnit, BusinessUnitResponseDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap() 
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<BusinessUnit, BusinessUnitUpdateDto>().ReverseMap();

        CreateMap<Location, LocationDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap()
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());

        CreateMap<Location, CreateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());

        CreateMap<Location, UpdateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());



        CreateMap<RegistrationCreateDto, Registration>()
            .ReverseMap();

        CreateMap<RegistrationUpdateDto, Registration>().ReverseMap();

        CreateMap<Registration, RegistrationDetailsDto>()
            .IncludeBase<Registration, RegistrationUpdateDto>();

        CreateMap<DocumentUpdateDto, Document>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Url, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null));

        CreateMap<DepartmentCreateDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ReverseMap();

        CreateMap<DepartmentDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.SubDepartments, opt => opt.Ignore()) 
            .ForMember(dest => dest.ParentDepartment, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<DepartmentUpdateDto, Department>().ReverseMap();

        CreateMap<BusinessUnit,BusinessUnitCreateDto>().ReverseMap();

        CreateMap<BusinessUnit, BusinessUnitResponseDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap() 
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<BusinessUnit, BusinessUnitUpdateDto>().ReverseMap();

        CreateMap<Location, LocationDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap()
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());

        CreateMap<Location, CreateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());

        CreateMap<Location, UpdateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore());



        CreateMap<RegistrationCreateDto, Registration>()
            .ReverseMap();

        CreateMap<RegistrationUpdateDto, Registration>().ReverseMap();

        CreateMap<Registration, RegistrationDetailsDto>()
            .IncludeBase<Registration, RegistrationUpdateDto>();

        CreateMap<Contract,ContractResponseDto>().ReverseMap();
        CreateMap<Contract, ContractCreateDto>().ReverseMap();
        CreateMap<Contract, ContractUpdateDto>().ReverseMap();


        CreateMap<FamilyMember, FamilyMemberDto>().ReverseMap();
        CreateMap<CreateFamilyMemberDto, FamilyMember>().ReverseMap();
        CreateMap<UpdateFamilyMemberDto, FamilyMember>().ReverseMap();

        CreateMap<Education, EducationDto>().ReverseMap();
        CreateMap<EducationCreateDto, Education>().ReverseMap();
        CreateMap<EducationUpdateDto, Education>().ReverseMap();
        
        CreateMap<Transaction, TransactionDto>().ReverseMap();
        CreateMap<TransactionCreateDto, Transaction>().ReverseMap();
        CreateMap<TransactionUpdateDto, Transaction>().ReverseMap();

        CreateMap<DocumentUser, DocumentUserDto>().ReverseMap();
        CreateMap<DocumentUser, DocumentUserCreateDto>().ReverseMap();
        CreateMap<DocumentUser, DocumentUserUpdateDto>().ReverseMap();
        CreateMap<AssetType, AssetTypeDto>().ReverseMap();
        CreateMap<AssetType, AssetTypeCreateDto>().ReverseMap();
        CreateMap<AssetType, AssetTypeUpdateDto>().ReverseMap();

        CreateMap<Asset, AssetDto>().ReverseMap();
        CreateMap<Asset, AssetCreateDto>().ReverseMap();
        CreateMap<Asset, AssetUpdateDto>().ReverseMap();

        CreateMap<AttendanceCreateDto, Attendance>();
        CreateMap<AttendanceUpdateDto, Attendance>();
        CreateMap<AttendanceBreak, BreakDto>()
            .ForMember(dest => dest.BreakTime, opt => opt.MapFrom(src => src.BreakInTime))
            .ForMember(dest => dest.BreakOutTime, opt => opt.MapFrom(src => src.BreakOutTime));

        CreateMap<Attendance, AttendanceResponseDto>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.UserName))
            .ForMember(dest => dest.WorkDuration, opt => opt.MapFrom(src =>
                src.CheckOutTime.HasValue ? src.CheckOutTime.Value - src.CheckInTime : (TimeSpan?)null))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Breaks, opt => opt.MapFrom(src => src.Breaks));

        CreateMap<LeaveRequestCreateDto, LeaveRequest>();

        CreateMap<LeaveRequest, LeaveRequestResponseDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee != null ? s.Employee.UserName : string.Empty))
            .ForMember(d => d.LeaveTypeName, o => o.MapFrom(s => s.LeaveType.ToString()))
            .ForMember(d => d.StatusName, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Duration, o => o.MapFrom(s => (s.EndDate.Date - s.StartDate.Date).Days + 1))
            .ForMember(d => d.ApprovedByName, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.UserName : null));

        CreateMap<LeaveBalance, LeaveBalanceDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee.UserName))
            .ForMember(d => d.RemainingAnnualLeave, o => o.MapFrom(s => s.AnnualLeave - s.UsedAnnualLeave))
            .ForMember(d => d.RemainingSickLeave, o => o.MapFrom(s => s.SickLeave - s.UsedSickLeave))
            .ForMember(d => d.RemainingEmergencyLeave, o => o.MapFrom(s => s.EmergencyLeave - s.UsedEmergencyLeave))
            .ForMember(d => d.RemainingMaternityLeave, o => o.MapFrom(s => s.MaternityLeave - s.UsedMaternityLeave))
            .ForMember(d => d.RemainingUnpaidLeave, o => o.MapFrom(s => s.UnpaidLeave - s.UsedUnpaidLeave));

        CreateMap<string, DateOnly>().ConvertUsing(s => DateOnly.Parse(s));
        CreateMap<DateTime, DateTime>().ConvertUsing(d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
        CreateMap<DateTime?, DateTime?>().ConvertUsing(d => d.HasValue
            ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : null);
    }
}
