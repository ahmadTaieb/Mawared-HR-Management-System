using Mawared.Entities;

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
    Task<bool> Complete();
    bool HasChanges();
    Task<Guid?> CheckAreaIfExists(string country, string region, string city, string? addressAr, string? addressEn );
    Task<Guid> CreateArea(Area area);
}

