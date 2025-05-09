using AutoMapper;
using Mawared.DTOs;
using Mawared.DTOs.Area;
using Mawared.DTOs.BusinessUnit;
using Mawared.DTOs.Company;
using Mawared.DTOs.Document;
using Mawared.DTOs.Registration;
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
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
        srcMember != null));

        

        CreateMap<CompanyResponseDto, Company>().ReverseMap()
            .ForMember(dest => dest.AdminName,
                opt => opt.MapFrom(src => src.Admin != null ?
                    src.Admin.UserName ?? src.Admin.UserName : null));

        CreateMap<GeneralInformationDto, Company>().ReverseMap();

        CreateMap<ContactInformationDto, Company>().ReverseMap();

        CreateMap<Area, AreaDto>();

        CreateMap<CompanyDto, Company>().ReverseMap();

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

        CreateMap<DepartmentUpdateDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore()) 
            .ForMember(dest => dest.CompanyId,opt => opt.Condition(src => src.CompanyId != null))
            .ForMember(dest => dest.ParentDepartment, opt => opt.Ignore())
            .ForMember(dest => dest.ParentDepartmentId , opt => opt.Condition(src => src.ParentDepartmentId != null))
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.SubDepartments, opt => opt.Ignore())
            .ForMember(dest => dest.NameAr, opt => opt.Condition(src => src.NameAr != null))
            .ForMember(dest => dest.NameEn, opt => opt.Condition(src => src.NameEn != null))
            .ForMember(dest => dest.Category, opt => opt.Condition(src => src.Category != null))
            .AfterMap((src, dest) => dest.UpdatedAt = DateTime.UtcNow)
            .ReverseMap();

        CreateMap<BusinessUnit, BusinessUnitDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap() 
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.CompanyId, opt => opt.Condition(src => src.CompanyId != null))
            .ForMember(dest => dest.NameAr, opt => opt.Condition(src => src.NameAr != null))
            .ForMember(dest => dest.NameEn, opt => opt.Condition(src => src.NameEn != null))
            .ForMember(dest => dest.Description, opt => opt.Condition(src => src.Description != null));
        CreateMap<Location, LocationDto>()
            .ForMember(dest => dest.ManagerName,
                opt => opt.MapFrom(src => src.Manager != null ?
                    src.Manager.KnownAs ?? src.Manager.UserName : null))
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore())
            .ForMember(dest => dest.Manager, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.NameAr, opt => opt.Condition(src => src.NameAr != null))
            .ForMember(dest => dest.NameEn, opt => opt.Condition(src => src.NameEn != null))
            .ForMember(dest => dest.ParentId, opt => opt.Condition(src => src.ParentId != null));

        CreateMap<Location, CreateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.NameAr, opt => opt.Condition(src => src.NameAr != null))
            .ForMember(dest => dest.NameEn, opt => opt.Condition(src => src.NameEn != null))
            .ForMember(dest => dest.ParentId, opt => opt.Condition(src => src.ParentId != null));

        CreateMap<Location, UpdateLocationDto>()
            .ReverseMap()
            .ForMember(dest => dest.NameAr, opt => opt.Condition(src => src.NameAr != null))
            .ForMember(dest => dest.NameEn, opt => opt.Condition(src => src.NameEn != null))
            .ForMember(dest => dest.ParentId, opt => opt.Condition(src => src.ParentId != null))
            .ForMember(dest => dest.ManagerId, opt => opt.Condition(src => src.ManagerId != null))
            .AfterMap((src, dest) => dest.UpdatedAt = DateTime.UtcNow);

        CreateMap<string, DateOnly>().ConvertUsing(s => DateOnly.Parse(s));
        CreateMap<DateTime, DateTime>().ConvertUsing(d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
        CreateMap<DateTime?, DateTime?>().ConvertUsing(d => d.HasValue
            ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : null);
    }
}
