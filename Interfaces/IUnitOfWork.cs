using Mawared.Data;
using Mawared.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Interfaces;

public interface IUnitOfWork
{
    IUserRepository UserRepository { get; }
    ICompanyRepository CompanyRepository { get; }
    IDepartmentRepository DepartmentRepository { get; }
    IDocumentRepository DocumentRepository { get; }
    ICompanyNotificationSettingsRepository CompanyNotificationSettingsRepository { get; }
    IBusinessUnitRepository BusinessUnitRepository { get; }
    IRegistrationRepository RegistrationRepository { get; }
    ILocationRepository LocationRepository { get; }
    IAreaRepository AreaRepository { get; }
    IFamilyMemberRepository FamilyMemberRepository { get; }
    IEducationRepository EducationRepository { get; }
    IAuditLogRepository AuditLogRepository { get; }
    IContractRepository ContractRepository { get; }
    IPreviousRecordRepository PreviousRecordRepository { get; }
    IScheduledChangeRepository ScheduledChangeRepository { get; }
    ISalaryRepository SalaryRepository { get; }
    ITransactionRepository TransactionRepository { get; }
    IDocumentTypeRepository DocumentTypeRepository { get; }
    IAssetTypeRepository AssetTypeRepository { get; }
    IAssetRepository AssetRepository { get; }
    IAttendanceRepository AttendanceRepository { get; }

     ICompanyPolicyRepository PolicyRepository { get; }
    Task<bool> Complete();
    bool HasChanges();
    
}

