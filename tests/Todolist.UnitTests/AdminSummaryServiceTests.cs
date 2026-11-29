using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.UnitTests;

public sealed class AdminSummaryServiceTests
{
    [Fact]
    public async Task CountsMembersAndStatusesWithoutReturningTaskDetails()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var database = new AppDbContext(options);
        await database.Database.EnsureCreatedAsync();
        var member = new User
        {
            Email = "member@example.test",
            NormalizedEmail = "member@example.test",
            PasswordHash = "hash",
            Role = UserRole.Member,
            CreatedAtUtc = DateTime.UtcNow
        };
        database.Users.AddRange(member, new User
        {
            Email = "admin@example.test",
            NormalizedEmail = "admin@example.test",
            PasswordHash = "hash",
            Role = UserRole.Admin,
            CreatedAtUtc = DateTime.UtcNow
        });
        database.TodoItems.AddRange(
            NewItem(member.Id, TodoStatus.Pending),
            NewItem(member.Id, TodoStatus.Completed));
        await database.SaveChangesAsync();

        var summary = await new AdminSummaryService(database).GetAsync();

        Assert.Equal(1, summary.MemberCount);
        Assert.Equal(1, summary.PendingCount);
        Assert.Equal(1, summary.CompletedCount);
    }

    private static TodoItem NewItem(Guid ownerId, TodoStatus status) => new()
    {
        OwnerUserId = ownerId,
        Title = "private",
        Status = status,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };
}
