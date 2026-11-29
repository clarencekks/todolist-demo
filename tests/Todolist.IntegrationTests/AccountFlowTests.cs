using System.IdentityModel.Tokens.Jwt;
using Microsoft.Data.Sqlite;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class AccountFlowTests
{
    [Fact]
    public async Task RegistrationAndLoginIssueSixtyMinuteCredential()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);

        var register = await TestClient.RegisterAsync(client, "member@example.test");
        Assert.Equal(System.Net.HttpStatusCode.Redirect, register.StatusCode);

        var login = await TestClient.LoginAsync(client, "member@example.test");
        Assert.Equal(System.Net.HttpStatusCode.Redirect, login.StatusCode);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(TestClient.GetJwtCookie(login));
        Assert.Equal("Member", jwt.Claims.Single(claim => claim.Type == "role").Value);
        Assert.Equal(TimeSpan.FromMinutes(60), jwt.ValidTo - jwt.ValidFrom);
    }

    [Fact]
    public async Task DuplicateEmailAndShortPasswordAreRejected()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        Assert.Equal(System.Net.HttpStatusCode.Redirect,
            (await TestClient.RegisterAsync(client, "member@example.test")).StatusCode);

        var duplicate = await TestClient.RegisterAsync(client, "MEMBER@example.test");
        Assert.Equal(System.Net.HttpStatusCode.OK, duplicate.StatusCode);
        var duplicateHtml = System.Net.WebUtility.HtmlDecode(
            await duplicate.Content.ReadAsStringAsync());
        Assert.Contains("已註冊", duplicateHtml);

        var shortPassword = await TestClient.RegisterAsync(client, "other@example.test", "short");
        Assert.Equal(System.Net.HttpStatusCode.OK, shortPassword.StatusCode);
        Assert.Contains("8", await shortPassword.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task PasswordIsHashedAndLogoutClearsCookie()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        await TestClient.RegisterAsync(client, "member@example.test");

        await using var connection = new SqliteConnection(
            $"Data Source={factory.DatabasePath}");
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT PasswordHash FROM Users LIMIT 1";
        var hash = (string)(await command.ExecuteScalarAsync())!;
        Assert.StartsWith("$2", hash);
        Assert.DoesNotContain("TestPassword123!", hash);

        var logout = await TestClient.PostFormAsync(client, "/Account/Logout", []);
        Assert.Equal(System.Net.HttpStatusCode.Redirect, logout.StatusCode);
        Assert.Contains(logout.Headers.GetValues("Set-Cookie"),
            value => value.StartsWith("TodoAuth=") && value.Contains("expires=", StringComparison.OrdinalIgnoreCase));
    }
}
