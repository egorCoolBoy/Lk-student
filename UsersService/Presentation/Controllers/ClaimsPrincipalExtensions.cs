using System.Security.Claims;

namespace Presentation.Controllers;

internal static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(id))
            throw new UnauthorizedAccessException("Missing name claim");
        return Guid.Parse(id);
    }
}
