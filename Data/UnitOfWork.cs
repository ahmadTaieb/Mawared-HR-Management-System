using Mawared.Interfaces;

namespace Mawared.Data;

public class UnitOfWork(
    DataContext context,
    IUserRepository userRepository,
    ICompanyRepository companyRepository,
    IDepartmentRepository departmentRepository,
    IDocumentRepository documentRepository,
    ICompanyNotificationSettingsRepository companyNotificationSettingsRepository,
    IBusinessUnitRepository businessUnitRepository,
    IRegistrationRepository registrationRepository,
    ILocationRepository locationRepository
) : IUnitOfWork
{
    public IUserRepository UserRepository => userRepository;
    public ICompanyRepository CompanyRepository => companyRepository;
    public IDepartmentRepository DepartmentRepository => departmentRepository;
    public IDocumentRepository DocumentRepository => documentRepository;
    public ICompanyNotificationSettingsRepository CompanyNotificationSettingsRepository => companyNotificationSettingsRepository;
    public IBusinessUnitRepository BusinessUnitRepository => businessUnitRepository;
    public IRegistrationRepository RegistrationRepository => registrationRepository;
    public ILocationRepository LocationRepository => locationRepository;
    public async Task<bool> Complete()
    {
        return await context.SaveChangesAsync() > 0;
    }

    public bool HasChanges()
    {
        return context.ChangeTracker.HasChanges();
    }
}

