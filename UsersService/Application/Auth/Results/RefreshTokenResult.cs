namespace UsersService.Application.Auth.Results;

public class RefreshTokenResult
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
