using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.UnitTests;

public sealed class ModelMappingTests
{
    [Fact]
    public void UserEmailAndTaskOwnershipHaveDatabaseIndexes()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        using var database = new AppDbContext(options);

        var user = database.Model.FindEntityType(typeof(User))!;
        var task = database.Model.FindEntityType(typeof(TodoItem))!;
        Assert.Contains(user.GetIndexes(), index => index.IsUnique
            && index.Properties.Single().Name == nameof(User.NormalizedEmail));
        Assert.Contains(task.GetIndexes(), index =>
            index.Properties.First().Name == nameof(TodoItem.OwnerUserId));
        Assert.Equal(200, task.FindProperty(nameof(TodoItem.Title))!.GetMaxLength());
    }
}
