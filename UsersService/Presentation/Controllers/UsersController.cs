using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersService;
using UsersService.Application.Users.Queries;
using UsersService.Presentation.DTO;
using UsersService.Presentation.DTO.GetEmails;

namespace Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var query = new GetMeQuery()
        {
            UserId = User.GetUserId()
        };
        var result = await _usersService.GetMeAsync(query);

        var responce = new  GetMeResponce()
        {
            UserId = result.Id,
            Email = result.Email,
            Role = result.Role,
            FullName = result.FullName
        };
        return Ok(responce);
    }

    [HttpGet("users/emails")]
    public async Task<IActionResult> GetUserEmails(GetEmailsRequest request)
    {
        var query = new GetEmailsQuery()
        {
            Ids = request.Ids,
        };

        var result = await _usersService.GetEmails(query);

        var responce = new GetEmailsResponce()
        {
            Emails = result.Emails,
        };
        return Ok(responce);
    }

    [Authorize(Roles = "HeadManager,Admin")]
    [HttpGet("Managers")]
    public async Task<IActionResult> GetManagers()
    {
        return Ok(await _usersService.GetManagers());
    }

    [HttpGet("manager/{id}")]
    public async Task<IActionResult> GetManager(Guid id)
    {
        return Ok(await _usersService.GetManager(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("Manager/{id}")]
    public async Task<IActionResult> DeleteManager(Guid id)
    {
        await _usersService.RemoveManager(id);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("Manager/{id}")]
    public async Task<IActionResult> UpdateManagerName(ChangeManagerName request)
    {
        var res = await _usersService.UpdateManagerName(request);
        return Ok(res);
    }
}
