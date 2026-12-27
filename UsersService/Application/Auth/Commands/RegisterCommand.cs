using UsersService.Domain;
using Contracts;
namespace UsersService.Application.Auth.Commands;

public class RegisterCommand
{
    public string Email { get; set; }
    public string Password { get; set; }
    public Role Role { get; set; }
    public string? FullName { get; set; }
}
