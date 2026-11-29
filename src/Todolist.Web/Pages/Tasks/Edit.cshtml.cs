using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Application.Services;

namespace Todolist.Web.Pages.Tasks;

public sealed class EditModel(TodoService tasks) : PageModel
{
    [BindProperty]
    public EditInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await tasks.GetAsync(UserId(), id, cancellationToken);
        if (item is null)
        {
            return NotFound("找不到此事項。");
        }

        Input = new EditInput
        {
            Title = item.Title,
            Notes = item.Notes,
            DueDate = item.DueDate
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await tasks.UpdateAsync(UserId(), id,
            Input.Title, Input.Notes, Input.DueDate, cancellationToken);
        if (result.NotFound)
        {
            return NotFound("找不到此事項。");
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return Page();
        }

        return LocalRedirect("/Tasks");
    }

    private Guid UserId() =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    public sealed class EditInput
    {
        [Required(ErrorMessage = "請輸入標題。")]
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}
