using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class TaskAuditTests
{
    [Fact]
    public async Task EditUpdatesTimestampAndFailedAuditRollsBackStatus()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        var register = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(register));
        var created = await client.PostAsJsonAsync("/api/tasks", new { title = "草稿" });
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = json.RootElement.GetProperty("id").GetString();
        var createdAt = json.RootElement.GetProperty("updatedAtUtc").GetDateTime();
        factory.Clock.UtcNow = factory.Clock.UtcNow.AddMinutes(1);

        var edit = await client.PutAsJsonAsync($"/api/tasks/{id}", new { title = "定稿" });
        using var edited = JsonDocument.Parse(await edit.Content.ReadAsStringAsync());
        Assert.True(edited.RootElement.GetProperty("updatedAtUtc").GetDateTime() > createdAt);

        await using var connection = new SqliteConnection($"Data Source={factory.DatabasePath}");
        await connection.OpenAsync();
        var trigger = connection.CreateCommand();
        trigger.CommandText = """
            CREATE TRIGGER RejectAudit BEFORE INSERT ON AuditEvents
            BEGIN SELECT RAISE(ABORT, 'audit unavailable'); END;
            """;
        await trigger.ExecuteNonQueryAsync();
        var failed = false;
        try
        {
            var response = await client.PatchAsJsonAsync($"/api/tasks/{id}/status",
                new { status = "completed" });
            failed = response.StatusCode == System.Net.HttpStatusCode.InternalServerError;
        }
        catch (DbUpdateException)
        {
            failed = true;
        }
        Assert.True(failed);

        var status = connection.CreateCommand();
        status.CommandText = "SELECT Status FROM TodoItems WHERE lower(Id) = lower($id)";
        status.Parameters.AddWithValue("$id", id);
        Assert.Equal("Pending", await status.ExecuteScalarAsync());
    }

    [Fact]
    public async Task StatusAndDeleteWriteDurableActorAndTimeRecords()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        var register = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestClient.GetJwtCookie(register));
        var created = await client.PostAsJsonAsync("/api/tasks", new { title = "稽核事項" });
        using var json = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = json.RootElement.GetProperty("id").GetString();

        await client.PatchAsJsonAsync($"/api/tasks/{id}/status", new { status = "completed" });
        await client.DeleteAsync($"/api/tasks/{id}");

        await using var connection = new SqliteConnection($"Data Source={factory.DatabasePath}");
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM AuditEvents
            WHERE lower(TargetTodoId) = lower($id)
              AND ActorUserId <> ''
              AND OccurredAtUtc <> ''
            """;
        command.Parameters.AddWithValue("$id", id);
        Assert.Equal(2L, (long)(await command.ExecuteScalarAsync())!);
    }
}
