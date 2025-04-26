using AutoMapper;
using Mawared.DTOs;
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

        CreateMap<GeneralInformationDto, Company>().ReverseMap()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null));

        CreateMap<ContactInformationDto, Company>().ReverseMap()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null));

        CreateMap<CompanyDto, Company>().ReverseMap()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null));
        CreateMap<Area, AreaDto>();

        CreateMap<CompanyDto, Company>().ReverseMap();

        CreateMap<DocumentDto, Document>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ReverseMap();

       

        CreateMap<DocumentUpdateDto, Document>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Url, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null));

        CreateMap<string, DateOnly>().ConvertUsing(s => DateOnly.Parse(s));
        CreateMap<DateTime, DateTime>().ConvertUsing(d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
        CreateMap<DateTime?, DateTime?>().ConvertUsing(d => d.HasValue
            ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : null);
    }
}
