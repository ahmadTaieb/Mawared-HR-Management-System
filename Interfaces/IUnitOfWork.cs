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
    Task<bool> Complete();
    bool HasChanges();
}

