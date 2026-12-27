using UsersService.Application.Users.Queries;
using UsersService.Application.Users.UsersResults;
using UsersService.Presentation.DTO;

namespace UsersService;

public interface IUsersService
{
    Task<GetMeResult> GetMeAsync(GetMeQuery query);
    Task<GetEmailsResult> GetEmails(GetEmailsQuery query);
    Task<List<GetMeResult>> GetManagers();
    Task RemoveManager(Guid id);
    Task<GetMeResult> GetManager(Guid id);
    Task<GetMeResult> UpdateManagerName(ChangeManagerName command);
}
