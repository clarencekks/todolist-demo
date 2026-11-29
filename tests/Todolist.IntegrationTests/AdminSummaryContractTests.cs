using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todolist.IntegrationTests.Support;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.IntegrationTests;

public sealed class AdminSummaryContractTests
{
    [Fact]
    public async Task AdminGetsCountsOnlyAndMemberGets401()
    {
        using var factory = new TodoWebApplicationFactory();
        using var member = TestClient.Create(factory);
        var registration = await TestClient.RegisterAsync(member, "member@example.test");
        member.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestClient.GetJwtCookie(registration));
        await member.PostAsJsonAsync("/api/tasks", new { title = "私人標題" });
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var admin = new User
        {
            Email = "admin@example.test",
            NormalizedEmail = "admin@example.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminPassword123!"),
            Role = UserRole.Admin,
            CreatedAtUtc = DateTime.UtcNow
        };
        database.Users.Add(admin);
        await database.SaveChangesAsync();
        using var adminClient = TestClient.Create(factory);
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestClient.CreateToken(factory, "Admin", subject: admin.Id.ToString()));

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await TestClient.Create(factory).GetAsync("/api/admin/summary")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await member.GetAsync("/api/admin/summary")).StatusCode);
        var response = await adminClient.GetAsync("/api/admin/summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"memberCount\":1", json);
        Assert.Contains("\"pendingCount\":1", json);
        Assert.DoesNotContain("私人標題", json);
    }
}
