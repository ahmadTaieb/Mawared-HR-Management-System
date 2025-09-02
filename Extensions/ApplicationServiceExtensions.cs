using Mawared.Data;
using Mawared.Data.Mawared.Repositories;
using Mawared.Helpers;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;
using Mawared.Services;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddControllers();
        services.AddDbContext<DataContext>(opt =>
        {
            opt.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        });
        services.AddCors();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICompanyService, CompanyService>();

        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<ICompanyNotificationSettingsRepository, CompanyNotificationSettingsRepository>();
        services.AddScoped<ICompanyNotificationSettingsService, CompanyNotificationSettingsService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        services.AddScoped<IBusinessUnitService, BusinessUnitService>();
        services.AddScoped<IBusinessUnitRepository, BusinessUnitRepository>();

        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<IRegistrationService, RegistrationService>();

        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<ILocationService, LocationService>();

        services.AddScoped<IAreaRepository, AreaRepository>();

        services.AddScoped<IDuplicateChecker, DuplicateChecker>();

        services.AddScoped<IAppUserService, AppUserService>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        services.AddScoped<IFamilyMemberRepository, FamilyMemberRepository>();
        services.AddScoped<IFamilyMemberService, FamilyMemberService>();
        services.AddScoped<IEducationRepository, EducationRepository>();
        services.AddScoped<IEducationService, EducationService>();

        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<IContractService, ContractService>();

        services.AddScoped<IScheduledChangeService, ScheduledChangeService>();
        services.AddScoped<IScheduledChangeRepository, ScheduledChangeRepository>();

        services.AddScoped<IPreviousRecordRepository, PreviousRecordrepository>();
        services.AddScoped<IPreviousRecordService, PreviousRecordService>();

        services.AddScoped<ISalaryRepository, SalaryRepository>();
        services.AddScoped<ISalaryService, SalaryService>();

        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ITransactionService, TransactionService>();

        services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
        services.AddScoped<IDocumentTypeService, DocumentTypeService>();

        services.AddScoped<IDocumentUserService, DocumentUserService>();
        services.AddScoped<IDocumentUserRepository, DocumentUserRepository>();
        services.AddScoped<IAssetTypeRepository, AssetTypeRepository>();
        services.AddScoped<IAssetTypeService, AssetTypeService>();

        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssetService, AssetService>();

        services.AddScoped<ICompanyPolicyRepository, CompanyPolicyRepository>();
        services.AddScoped<IPolicyService, PolicyService>();

        services.AddScoped<IDataSeedService, DataSeedService>();

        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IAttendanceService, AttendanceService>();

        services.AddScoped<ILeaveRepository,LeaveRepository>();
        services.AddScoped<ILeaveService, LeaveService>();

        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        return services;
    }
}
