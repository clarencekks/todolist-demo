using Microsoft.AspNetCore.Mvc.RazorPages;
using Todolist.Web.Application.Services;

namespace Todolist.Web.Pages.Admin;

public sealed class SummaryModel(AdminSummaryService summaryService) : PageModel
{
    public AdminSummary Summary { get; private set; } = new(0, 0, 0);

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Summary = await summaryService.GetAsync(cancellationToken);
}
