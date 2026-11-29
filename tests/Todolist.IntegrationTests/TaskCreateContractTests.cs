using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class TaskCreateContractTests
{
    [Fact]
    public async Task MemberCanCreateListAndGetOnlyOwnTask()
    {
        using var factory = new TodoWebApplicationFactory();
        using var memberA = TestClient.Create(factory);
        using var memberB = TestClient.Create(factory);
        var registerA = await TestClient.RegisterAsync(memberA, "a@example.test");
        var registerB = await TestClient.RegisterAsync(memberB, "b@example.test");
        memberA.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(registerA));
        memberB.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(registerB));

        var create = await memberA.PostAsJsonAsync("/api/tasks",
            new { title = "  買牛奶  ", notes = "兩瓶", dueDate = "2026-12-01" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        using var created = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var id = created.RootElement.GetProperty("id").GetString();
        Assert.Equal("買牛奶", created.RootElement.GetProperty("title").GetString());
        Assert.Equal("pending", created.RootElement.GetProperty("status").GetString());

        var list = await memberA.GetStringAsync("/api/tasks");
        Assert.Contains("買牛奶", list);
        Assert.Equal(HttpStatusCode.OK, (await memberA.GetAsync($"/api/tasks/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await memberB.GetAsync($"/api/tasks/{id}")).StatusCode);
    }

    [Fact]
    public async Task BlankOrLongTitleIsRejected()
    {
        using var factory = new TodoWebApplicationFactory();
        using var member = TestClient.Create(factory);
        var register = await TestClient.RegisterAsync(member, "a@example.test");
        member.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(register));

        Assert.Equal(HttpStatusCode.BadRequest,
            (await member.PostAsJsonAsync("/api/tasks", new { title = "  " })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await member.PostAsJsonAsync("/api/tasks", new { title = new string('x', 201) })).StatusCode);
    }
}
