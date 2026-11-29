using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class TaskMutationPageTests
{
    [Fact]
    public async Task EditPageAndListActionsUpdateVisibleTask()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        var register = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(register));
        var created = await client.PostAsJsonAsync("/api/tasks", new { title = "草稿" });
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = json.RootElement.GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.OK,
            (await client.GetAsync($"/Tasks/Edit/{id}")).StatusCode);
        var edit = await TestClient.PostFormAsync(client, $"/Tasks/Edit/{id}",
            new Dictionary<string, string> { ["Input.Title"] = "完成草稿" });
        Assert.Equal(HttpStatusCode.Redirect, edit.StatusCode);
        Assert.Contains("完成草稿", System.Net.WebUtility.HtmlDecode(
            await client.GetStringAsync("/Tasks")));

        Assert.Equal(HttpStatusCode.Redirect,
            (await TestClient.PostFormAsync(client, $"/Tasks?handler=Complete&id={id}", []))
            .StatusCode);
        Assert.Contains("完成草稿", System.Net.WebUtility.HtmlDecode(
            await client.GetStringAsync("/Tasks?status=completed")));
        Assert.Equal(HttpStatusCode.Redirect,
            (await TestClient.PostFormAsync(client, $"/Tasks?handler=Reopen&id={id}", []))
            .StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,
            (await TestClient.PostFormAsync(client, $"/Tasks?handler=Delete&id={id}", []))
            .StatusCode);
        Assert.Contains("尚無待辦事項", await client.GetStringAsync("/Tasks"));
    }

    [Fact]
    public async Task MissingTaskEditShowsNotFound()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        await TestClient.RegisterAsync(client, "member@example.test");
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"/Tasks/Edit/{Guid.NewGuid()}")).StatusCode);
    }

    [Fact]
    public async Task ExpiredBrowserCredentialReturnsToSignIn()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        client.DefaultRequestHeaders.Add("Cookie",
            "TodoAuth=" + TestClient.CreateToken(
                factory, "Member", DateTime.UtcNow.AddMinutes(-5)));

        var response = await client.GetAsync("/Tasks");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Account/Login?expired=1", response.Headers.Location?.ToString());
    }
}
