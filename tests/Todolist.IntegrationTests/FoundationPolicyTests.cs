using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class FoundationPolicyTests
{
    [Fact]
    public async Task HttpRequestsRedirectToHttps()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync("/");

        Assert.Equal(System.Net.HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.StartsWith("https://", response.Headers.Location?.ToString());
    }

    [Fact]
    public void RazorPageAntiforgeryIsRegistered()
    {
        using var factory = new TodoWebApplicationFactory();
        Assert.NotNull(factory.Services.GetService<IAntiforgery>());
    }

    [Fact]
    public void LoggingProviderChangesByEnvironment()
    {
        using var development = new TodoWebApplicationFactory();
        using var production = new TodoWebApplicationFactory("Production");

        Assert.Contains(development.Services.GetServices<ILoggerProvider>(),
            provider => provider.GetType().Name.Contains("ConsoleLoggerProvider"));
        Assert.Contains(production.Services.GetServices<ILoggerProvider>(),
            provider => provider.GetType().Name.Contains("ApplicationInsightsLoggerProvider"));
    }
}
