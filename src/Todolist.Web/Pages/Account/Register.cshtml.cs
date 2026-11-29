using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;
using Todolist.Web.Security;

namespace Todolist.Web.Pages.Account;

public sealed class RegisterModel(
    AccountService accounts, JwtTokenService tokens, IClock clock) : PageModel
{
    [BindProperty]
    public RegistrationInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await accounts.RegisterAsync(
            Input.Email, Input.Password, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return Page();
        }

        Response.Cookies.Append(JwtTokenService.CookieName, tokens.Create(result.User!),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = clock.UtcNow.AddMinutes(60),
                IsEssential = true
            });
        return LocalRedirect("/Tasks");
    }

    public sealed class RegistrationInput
    {
        [Required(ErrorMessage = "請輸入電子郵件。")]
        [EmailAddress(ErrorMessage = "請輸入有效的電子郵件。")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入密碼。")]
        [MinLength(8, ErrorMessage = "密碼至少需要 8 個字元。")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
