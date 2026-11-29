using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.Web.Application.Services;

public sealed record AdminSummary(int MemberCount, int PendingCount, int CompletedCount);

public sealed class AdminSummaryService(AppDbContext database)
{
    public async Task<AdminSummary> GetAsync(CancellationToken cancellationToken = default)
    {
        var members = await database.Users.CountAsync(
            user => user.Role == UserRole.Member, cancellationToken);
        var pending = await database.TodoItems.CountAsync(
            item => item.Status == TodoStatus.Pending, cancellationToken);
        var completed = await database.TodoItems.CountAsync(
            item => item.Status == TodoStatus.Completed, cancellationToken);
        return new(members, pending, completed);
    }
}
