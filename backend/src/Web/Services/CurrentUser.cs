using System.Security.Claims;
using Application.Commons.Interfaces.Auth;

namespace GamerHub.Web.Services;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
{
    public Guid Id
    {
        get
        {
            var idString = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(idString, out var guid) ? guid : Guid.Empty;
        }
    }
}