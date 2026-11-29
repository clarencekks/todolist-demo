using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Todolist.UnitTests.Support;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.UnitTests;

public sealed class TodoServiceCreateTests
{
    [Fact]
    public async Task CreateTrimsTitleAndListsOnlyOwnersPendingTasks()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options;
        await using var database = new AppDbContext(options);
        await database.Database.EnsureCreatedAsync();
        var owner = new User
        {
            Email = "owner@example.test",
            NormalizedEmail = "owner@example.test",
            PasswordHash = "$2a$dummy",
            CreatedAtUtc = DateTime.UtcNow
        };
        database.Users.Add(owner);
        await database.SaveChangesAsync();
        var clock = new FixedClock(DateTimeOffset.UtcNow);
        var service = new TodoService(database, clock, NullLogger<TodoService>.Instance);

        var result = await service.CreateAsync(owner.Id, "  買牛奶  ", null, null);
        var list = await service.ListAsync(owner.Id, TodoStatus.Pending);

        Assert.True(result.Succeeded);
        Assert.Equal("買牛奶", result.Item!.Title);
        Assert.Equal(TodoStatus.Pending, result.Item.Status);
        Assert.Single(list);
        Assert.Empty(await service.ListAsync(Guid.NewGuid(), TodoStatus.Pending));
    }
}
