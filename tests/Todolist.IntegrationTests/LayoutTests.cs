using Microsoft.AspNetCore.Mvc.Testing;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class LayoutTests
{
    [Fact]
    public async Task HomePageUsesSharedNavigation()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var html = await client.GetStringAsync("/");

        Assert.Contains("<nav", html);
        Assert.Contains("待辦清單", html);
    }
}
