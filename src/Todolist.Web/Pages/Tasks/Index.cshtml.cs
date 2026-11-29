using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;

namespace Todolist.Web.Pages.Tasks;

public sealed class IndexModel(TodoService tasks) : PageModel
{
    [BindProperty]
    public CreateInput Input { get; set; } = new();

    public IReadOnlyList<TodoItem> Items { get; private set; } = [];
    public string StatusFilter { get; private set; } = "pending";

    public async Task<IActionResult> OnGetAsync(string? status, CancellationToken cancellationToken)
    {
        StatusFilter = status?.ToLowerInvariant() switch
        {
            "completed" => "completed",
            "all" => "all",
            _ => "pending"
        };
        var filter = StatusFilter switch
        {
            "completed" => TodoStatus.Completed,
            "all" => (TodoStatus?)null,
            _ => TodoStatus.Pending
        };
        Items = await tasks.ListAsync(UserId(), filter, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var result = await tasks.CreateAsync(
                UserId(), Input.Title, Input.Notes, Input.DueDate, cancellationToken);
            if (result.Succeeded)
            {
                return RedirectToPage();
            }

            ModelState.AddModelError(string.Empty, result.Error!);
        }

        Items = await tasks.ListAsync(UserId(), TodoStatus.Pending, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var result = await tasks.ChangeStatusAsync(
            UserId(), id, TodoStatus.Completed, cancellationToken);
        return result.NotFound ? NotFound("找不到此事項。") : RedirectToPage();
    }

    public async Task<IActionResult> OnPostReopenAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var result = await tasks.ChangeStatusAsync(
            UserId(), id, TodoStatus.Pending, cancellationToken);
        return result.NotFound ? NotFound("找不到此事項。") : RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await tasks.DeleteAsync(UserId(), id, cancellationToken);
        return deleted ? RedirectToPage() : NotFound("找不到此事項。");
    }

    private Guid UserId() =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    public sealed class CreateInput
    {
        [Required(ErrorMessage = "請輸入標題。")]
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}
