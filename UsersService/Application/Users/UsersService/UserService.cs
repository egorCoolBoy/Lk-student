using Contracts;
using Microsoft.EntityFrameworkCore;
using UsersService.Application.Users.Queries;
using UsersService.Application.Users.UsersResults;
using UsersService.Infrastructure.AppDbContext;
using UsersService.Presentation.DTO;

namespace UsersService;

public class UserService : IUsersService
{
    private readonly AppDbContext _dbContext;

    public UserService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetMeResult> GetMeAsync(GetMeQuery query)
    {
        var user = await _dbContext.Users.FindAsync(query.UserId);
        if (user == null)
            throw new InvalidOperationException("User not found");

        return new GetMeResult
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            FullName = user.FullName
        };
    }

    public async Task<GetEmailsResult> GetEmails(GetEmailsQuery query)
    {
        var users = await _dbContext.Users
            .Where(u => query.Ids.Contains(u.Id))
            .Select(u => new { u.Id, u.Email })
            .ToListAsync();
        if (users.Count == 0)
            throw new InvalidOperationException("Users not found");

        return new GetEmailsResult
        {
            Emails = users.ToDictionary(x => x.Id, x => x.Email)
        };
    }

    public async Task<List<GetMeResult>> GetManagers()
    {
        var managers = await _dbContext.Users.Where(u => u.Role == Role.Manager || u.Role == Role.HeadManager)
            .Select(u => new GetMeResult
                {
                    Id = u.Id,
                    Email = u.Email,
                    Role = u.Role,
                    FullName = u.FullName
                }
            ).ToListAsync();
        return managers;
    }
    
    public async Task RemoveManager(Guid id)
    {
        var user = await _dbContext.Users.FindAsync(id);

        if (user == null)
            throw new InvalidOperationException("User not found");
        if (user.Role == Role.Applicant || user.Role == Role.Admin)
            throw new InvalidOperationException("You cannot remove the applicant and admin");

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<GetMeResult> GetManager(Guid id)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user == null || user.Role != Role.Manager)
            throw new InvalidOperationException("Manager not found");
        var userDto = new GetMeResult
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            FullName = user.FullName
        };
        return userDto;
    }

    public async Task<GetMeResult> UpdateManagerName(ChangeManagerName command)
    {
        var user =await _dbContext.Users.FindAsync(command.Id);
        if (user == null)
            throw new KeyNotFoundException("User not found");
        if(user.Role == Role.Applicant || user.Role == Role.Admin)
            throw new InvalidOperationException("You cannot update the applicant and admin");
        user.FullName = command.Name;
        await _dbContext.SaveChangesAsync();
        
        return new GetMeResult()
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            FullName = user.FullName
        };
    }
}
