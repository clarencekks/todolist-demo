using System.Net;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class MemberJourneyTests
{
    [Fact]
    public async Task RegisteredMemberKeepsPrivateTaskAcrossSignIn()
    {
        using var factory = new TodoWebApplicationFactory();
        using var memberA = TestClient.Create(factory);
        using var memberB = TestClient.Create(factory);
        await TestClient.RegisterAsync(memberA, "a@example.test");
        await TestClient.RegisterAsync(memberB, "b@example.test");

        var empty = await memberA.GetStringAsync("/Tasks");
        Assert.Contains("尚無待辦事項", empty);

        var create = await TestClient.PostFormAsync(memberA, "/Tasks",
            new Dictionary<string, string> { ["Input.Title"] = "完成報告" });
        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
        Assert.Contains("完成報告", System.Net.WebUtility.HtmlDecode(
            await memberA.GetStringAsync("/Tasks")));
        Assert.DoesNotContain("完成報告", System.Net.WebUtility.HtmlDecode(
            await memberB.GetStringAsync("/Tasks")));

        await TestClient.PostFormAsync(memberA, "/Account/Logout", []);
        await TestClient.LoginAsync(memberA, "a@example.test");
        Assert.Contains("完成報告", System.Net.WebUtility.HtmlDecode(
            await memberA.GetStringAsync("/Tasks")));
    }
}
