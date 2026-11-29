using Microsoft.Extensions.DependencyInjection;
using Todolist.IntegrationTests.Support;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.IntegrationTests;

public sealed class AdminBootstrapTests
{
    [Fact]
    public async Task OperatorCanSeedOneAdminWithoutEchoingPassword()
    {
        using var factory = new TodoWebApplicationFactory();
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        using var output = new StringWriter();
        var first = await AdminBootstrap.SeedAsync(database, "admin@example.test",
            () => "PrivatePassword123!", output);
        var second = await AdminBootstrap.SeedAsync(database, "admin@example.test",
            () => "PrivatePassword123!", output);

        Assert.True(first);
        Assert.False(second);
        var admin = Assert.Single(database.Users);
        Assert.Equal(UserRole.Admin, admin.Role);
        Assert.True(BCrypt.Net.BCrypt.Verify("PrivatePassword123!", admin.PasswordHash));
        Assert.DoesNotContain("PrivatePassword123!", output.ToString());
    }

    [Fact]
    public async Task PublicRegistrationCannotChooseAdminRole()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        await TestClient.PostFormAsync(client, "/Account/Register", new Dictionary<string, string>
        {
            ["Input.Email"] = "member@example.test",
            ["Input.Password"] = "TestPassword123!",
            ["Input.Role"] = "Admin"
        });
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(UserRole.Member, Assert.Single(database.Users).Role);
    }
}
