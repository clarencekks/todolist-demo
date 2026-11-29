using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todolist.IntegrationTests.Support;
using Todolist.Web.Infrastructure;

namespace Todolist.IntegrationTests;

public sealed class ModelMigrationTests
{
    [Fact]
    public async Task InitialMigrationCreatesUserAndTodoTables()
    {
        using var factory = new TodoWebApplicationFactory();
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Empty(await database.Database.GetPendingMigrationsAsync());
        Assert.Equal(0, await database.Users.CountAsync());
        Assert.Equal(0, await database.TodoItems.CountAsync());
    }
}
