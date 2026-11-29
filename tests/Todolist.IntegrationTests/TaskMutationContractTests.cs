using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class TaskMutationContractTests
{
    [Fact]
    public async Task MemberCanEditCompleteFilterReopenAndDelete()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        var register = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(register));
        var created = await client.PostAsJsonAsync("/api/tasks", new { title = "初稿" });
        using var createdJson = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("id").GetString();

        var edit = await client.PutAsJsonAsync($"/api/tasks/{id}",
            new { title = "定稿", notes = "檢查", dueDate = "2026-11-28" });
        Assert.Equal(HttpStatusCode.OK, edit.StatusCode);
        Assert.Contains("定稿", await edit.Content.ReadAsStringAsync());

        var complete = await client.PatchAsJsonAsync($"/api/tasks/{id}/status",
            new { status = "completed" });
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        Assert.Contains(id!, await client.GetStringAsync("/api/tasks?status=completed"));
        Assert.DoesNotContain(id!, await client.GetStringAsync("/api/tasks?status=pending"));

        Assert.Equal(HttpStatusCode.OK,
            (await client.PatchAsJsonAsync($"/api/tasks/{id}/status",
                new { status = "pending" })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,
            (await client.DeleteAsync($"/api/tasks/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"/api/tasks/{id}")).StatusCode);
    }

    [Fact]
    public async Task InvalidAndCrossOwnerMutationsAreRejected()
    {
        using var factory = new TodoWebApplicationFactory();
        using var owner = TestClient.Create(factory);
        using var other = TestClient.Create(factory);
        var ownerRegister = await TestClient.RegisterAsync(owner, "owner@example.test");
        var otherRegister = await TestClient.RegisterAsync(other, "other@example.test");
        owner.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(ownerRegister));
        other.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(otherRegister));
        var created = await owner.PostAsJsonAsync("/api/tasks", new { title = "私人事項" });
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = json.RootElement.GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.BadRequest,
            (await owner.PutAsJsonAsync($"/api/tasks/{id}", new { title = " " })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await other.DeleteAsync($"/api/tasks/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await other.PatchAsJsonAsync($"/api/tasks/{id}/status",
                new { status = "completed" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await owner.PatchAsJsonAsync($"/api/tasks/{id}/status",
                new { status = "unknown" })).StatusCode);
    }
}
