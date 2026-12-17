using System.Security.Claims;
using Casino.Application.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Casino.Web.Filters;

// Globální filtr (registrovaný v Program.cs): přihlášený uživatel, který byl mezitím zablokován
// nebo smazán, nesmí volat žádnou akci controlleru. Odhlásí se a přesměruje na /login?blocked=1 s hláškou.
// Bez odhlášení by vznikla smyčka: /login přihlášeného posílá na /, a / by ho zase odmítlo.
public class BlockedUserFilter : IAsyncAuthorizationFilter
{
    private readonly ICheckUserAccessUseCase _checkUserAccess;

    public BlockedUserFilter(ICheckUserAccessUseCase checkUserAccess)
    {
        _checkUserAccess = checkUserAccess;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        if (httpContext.User.Identity?.IsAuthenticated != true)
        {
            return; // nepřihlášené řeší [Authorize] / AuthorizeFilter
        }

        var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is not null && await _checkUserAccess.CanAccessAsync(userId, httpContext.RequestAborted))
        {
            return;
        }

        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.Result = new RedirectResult("/login?blocked=1");
    }
}
