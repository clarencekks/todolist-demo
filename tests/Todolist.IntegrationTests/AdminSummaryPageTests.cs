using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todolist.IntegrationTests.Support;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.IntegrationTests;

public sealed class AdminSummaryPageTests
{
    [Fact]
    public async Task AdminPageShowsCountsButNotTaskContent()
    {
        using var factory = new TodoWebApplicationFactory();
        using var member = TestClient.Create(factory);
        var registration = await TestClient.RegisterAsync(member, "member@example.test");
        member.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", TestClient.GetJwtCookie(registration));
        await member.PostAsJsonAsync("/api/tasks", new { title = "不能出現在概況的標題" });
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        database.Users.Add(new User
        {
            Email = "admin@example.test",
            NormalizedEmail = "admin@example.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminPassword123!"),
            Role = UserRole.Admin,
            CreatedAtUtc = DateTime.UtcNow
        });
        await database.SaveChangesAsync();
        using var admin = TestClient.Create(factory);
        await TestClient.LoginAsync(admin, "admin@example.test", "AdminPassword123!");

        var memberResponse = await member.GetAsync("/Admin/Summary");
        Assert.NotEqual(HttpStatusCode.OK, memberResponse.StatusCode);
        var response = await admin.GetAsync("/Admin/Summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = System.Net.WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Contains("會員數", html);
        Assert.DoesNotContain("不能出現在概況的標題", html);
    }
}
