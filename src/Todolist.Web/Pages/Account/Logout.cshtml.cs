using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Security;

namespace Todolist.Web.Pages.Account;

public sealed class LogoutModel : PageModel
{
    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        Response.Cookies.Delete(JwtTokenService.CookieName,
            new CookieOptions { Secure = true, SameSite = SameSiteMode.Strict });
        return RedirectToPage("/Account/Login");
    }
}
