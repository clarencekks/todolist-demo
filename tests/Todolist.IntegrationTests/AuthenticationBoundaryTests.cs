using System.Net;
using System.Net.Http.Headers;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class AuthenticationBoundaryTests
{
    [Fact]
    public async Task ApiRequiresBearerHeaderEvenWhenBrowserHasCookie()
    {
        using var factory = new TodoWebApplicationFactory();
        using var browser = TestClient.Create(factory);
        await TestClient.RegisterAsync(browser, "member@example.test");

        var response = await browser.GetAsync("/api/tasks");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.Single().Scheme);
    }

    [Fact]
    public async Task ExpiredAndWrongRoleTokensReturn401()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestClient.CreateToken(factory, "Member", DateTime.UtcNow.AddMinutes(-5)));
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/tasks")).StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestClient.CreateToken(factory, "Admin"));
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/tasks")).StatusCode);
    }
}
