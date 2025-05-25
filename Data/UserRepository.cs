using AutoMapper.QueryableExtensions;
using AutoMapper;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using Mawared.Helpers;
using Mawared.DTOs;
using Mawared.DTOs.Employee;

namespace Mawared.Data;


public class UserRepository(DataContext context, IMapper mapper) : IUserRepository
{
    public async Task<AppUserResponseDto?> GetMemberAsync(string username, bool isCurrentUser)
    {
        var query = context.Users
            .Where(x => x.UserName == username)
            .ProjectTo<AppUserResponseDto>(mapper.ConfigurationProvider)
            .AsQueryable();

        if (isCurrentUser) query = query.IgnoreQueryFilters();

        return await query.FirstOrDefaultAsync();
    }

    public async Task<PagedList<MemberDto>> GetMembersAsync(UserParams userParams)
    {
        var query = context.Users.AsQueryable();

        query = query.Where(x => x.UserName != userParams.CurrentUsername);

        if (userParams.Gender != null)
        {
            query = query.Where(x => x.Gender == userParams.Gender);
        }

        var minDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-userParams.MaxAge - 1));
        var maxDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-userParams.MinAge));

        query = query.Where(x => x.DateOfBirth >= minDob && x.DateOfBirth <= maxDob);

        query = userParams.OrderBy switch
        {
            "created" => query.OrderByDescending(x => x.Created),
            _ => query.OrderByDescending(x => x.LastActive)
        };

        return await PagedList<MemberDto>.CreateAsync(query.ProjectTo<MemberDto>(mapper.ConfigurationProvider),
            userParams.PageNumber, userParams.PageSize);

    }

    public async Task<AppUser?> GetUserByIdAsync(Guid? id)
    {
        return await context.Users.FindAsync(id);
    }

   
    public async Task<AppUser?> GetUserByUsernameAsync(string username)
    {
        return await context.Users
            .SingleOrDefaultAsync(x => x.UserName == username);
    }

    public async Task<IEnumerable<AppUser>> GetUsersAsync()
    {
        return await context.Users
            .ToListAsync();
    }

    public void Update(AppUser user)
    {
        context.Entry(user).State = EntityState.Modified;
    }
    public async Task<AppUser> GetByIdAsync(Guid id)
    {
        return await context.Users
            .Include(u => u.Company)
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
    

    public async Task<AppUser> GetByEmailAsync(string email)
    {
        return await context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(AppUser user)
    {
        await context.Users.AddAsync(user);
    }

    public async Task UpdateAsync(AppUser user)
    {
        context.Entry(user).State = EntityState.Modified;
    }

    public async Task DeleteAsync(AppUser user)
    {
        context.Users.Remove(user);
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        return await context.Users.AnyAsync(u => u.Email == email);
    }
    public async Task<IEnumerable<AppUser>> GetCompanyEmployees(Guid companyId)
    {
        return await context.Users.Where(x => x.CompanyId == companyId).ToListAsync();
    }

}
