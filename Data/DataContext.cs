using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mawared.Entities;
using System.Reflection.Emit;

namespace Mawared.Data;

public class DataContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, Guid,
    IdentityUserClaim<Guid>, AppUserRole, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>,
    IdentityUserToken<Guid>>(options)
{
    public DbSet<Company> Companies { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<CompanyNotificationSettings> CompanyNotificationSettings { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<BusinessUnit> BusinessUnits { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<FamilyMember> FamilyMembers { get; set; }
    public DbSet<Education> Educations { get; set; }
    public DbSet<PreviousRecord> PreviousRecords { get; set; }
    public DbSet<ScheduledChange> ScheduledChanges { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<SalaryComponent> SalaryComponents { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<DocumentUser> DocumentUsers { get; set; }
    public DbSet<AssetType> AssetTypes { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<CompanyPolicy> CompanyPolicies { get; set; }
    public DbSet<PolicyRule> PolicyRules { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<AttendanceBreak> AttendanceBreaks { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveBalance> LeaveBalances { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>()
            .HasMany(ur => ur.UserRoles)
            .WithOne(u => u.User)
            .HasForeignKey(ur => ur.UserId)
            .IsRequired();

        builder.Entity<AppRole>()
            .HasMany(ur => ur.UserRoles)
            .WithOne(u => u.Role)
            .HasForeignKey(ur => ur.RoleId)
        .IsRequired();

        builder.Entity<Company>()
        .HasOne(o => o.Admin)
        .WithMany()
        .HasForeignKey(o => o.AdminId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<Document>()
            .HasOne(d => d.Company)
            .WithMany(c => c.Documents)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<Department>()
            .HasOne(d => d.Company)
            .WithMany(c => c.Departments)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<Department>()
            .HasOne(d => d.ParentDepartment)
            .WithMany(d => d.SubDepartments)
            .HasForeignKey(d => d.ParentDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AppUser>()
            .HasOne(a => a.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(a => a.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<AppUser>()
            .HasOne(a => a.Location)
            .WithMany(d => d.Employees)
            .HasForeignKey(a => a.LocationId)
            .OnDelete(DeleteBehavior.SetNull);

        //builder.Entity<Department>()
        //    .HasOne(d => d.Manager)
        //    .WithMany()
        //    .HasForeignKey(d => d.ManagerId)
        //    .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Department>()
            .HasOne(d => d.Manager)
            .WithMany(a => a.ManagedDepartments)
            .HasForeignKey(d => d.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<BusinessUnit>()
            .HasOne(wu => wu.Manager)
            .WithMany()
            .HasForeignKey(wu => wu.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BusinessUnit>()
            .HasOne(x => x.Company)
            .WithMany(q => q.BusinessUnits)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Registration>()
            .HasOne(a => a.Company)
            .WithMany(b => b.Registrations)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Cascade); 

        builder.Entity<Registration>()
            .HasOne(r => r.ParentRegistration)
            .WithMany(r => r.SubRegistrations)
            .HasForeignKey(r => r.ParentRegistrationId)
            .OnDelete(DeleteBehavior.NoAction); 

        builder.Entity<ScheduledChange>()
            .HasOne(s => s.AppUser)
            .WithMany(s=> s.ScheduledChanges)
            .HasForeignKey(s => s.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PreviousRecord>()
            .HasOne(s => s.AppUser)
            .WithMany(s => s.PreviousRecords)
            .HasForeignKey(s => s.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<Transaction>()
            .HasOne(t => t.AppUser)
            .WithMany(s=>s.Transactions)
            .HasForeignKey(t => t.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<AppUser>()
        .HasOne(u => u.Location)
        .WithMany(l => l.Employees)
        .HasForeignKey(u => u.LocationId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PolicyRule>()
                .HasOne(r => r.Policy)
                .WithMany(p => p.PolicyRules)
                .HasForeignKey(r => r.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CompanyPolicy>()
                .HasOne(p => p.Company)
                .WithMany(c => c.CompanyPolicies)
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(u => u.Attendances) 
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<AppUser>()
                .HasMany(u => u.Attendances)
                .WithOne(a => a.Employee)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Attendance>()
            .HasMany(a => a.Breaks)
            .WithOne(b => b.Attendance)
            .HasForeignKey(b => b.AttendanceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<LeaveRequest>()
            .HasOne(l => l.Employee)
            .WithMany() 
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<LeaveRequest>()
            .HasOne(l => l.ApprovedBy)
            .WithMany()
            .HasForeignKey(l => l.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<LeaveBalance>()
            .HasOne(lb => lb.Employee)
            .WithOne()
            .HasForeignKey<LeaveBalance>(lb => lb.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);



    }
}
