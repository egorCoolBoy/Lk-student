using UsersService.Application.Auth.Commands;
using UsersService.Application.Auth.Results;

namespace UsersService.Application.Auth;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(RegisterCommand command);
    Task<RegisterResult> RegisterManagerAsync(RegisterManagerCommand command);

    Task<LoginResult> LoginAsync(LoginCommand command);
    Task LogoutAsync(LogoutCommand command);

    Task<RefreshTokenResult> RefreshTokenAsync(RefreshTokenCommand command);

    Task ChangePasswordAsync(ChangePasswordCommand command);

    Task ChangeEmailAsync(ChangeEmailCommand command);
}
