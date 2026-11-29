using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;
using Todolist.Web.Security;

namespace Todolist.Web.Pages.Account;

public sealed class LoginModel(
    AccountService accounts, JwtTokenService tokens, IClock clock) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public bool Expired { get; private set; }

    public void OnGet(bool expired = false)
    {
        Expired = expired;
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await accounts.AuthenticateAsync(
            Input.Email, Input.Password, cancellationToken);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "電子郵件或密碼不正確。");
            return Page();
        }

        Response.Cookies.Append(JwtTokenService.CookieName, tokens.Create(user),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = clock.UtcNow.AddMinutes(60),
                IsEssential = true
            });
        return LocalRedirect(user.Role == UserRole.Admin ? "/Admin/Summary" : "/Tasks");
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "請輸入電子郵件。")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入密碼。")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
