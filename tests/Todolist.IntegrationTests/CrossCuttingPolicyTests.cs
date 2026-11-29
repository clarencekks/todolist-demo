using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class CrossCuttingPolicyTests
{
    [Theory]
    [InlineData("GET", "/api/tasks")]
    [InlineData("POST", "/api/tasks")]
    [InlineData("GET", "/api/tasks/11111111-1111-1111-1111-111111111111")]
    [InlineData("PUT", "/api/tasks/11111111-1111-1111-1111-111111111111")]
    [InlineData("PATCH", "/api/tasks/11111111-1111-1111-1111-111111111111/status")]
    [InlineData("DELETE", "/api/tasks/11111111-1111-1111-1111-111111111111")]
    [InlineData("GET", "/api/admin/summary")]
    [InlineData("GET", "/api/openapi/v1.json")]
    public async Task EveryApiRouteRequiresBearer(string method, string path)
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UnauthorizedApiResponseMatchesDocumentedErrorShape()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        var response = await client.GetAsync("/api/tasks");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.Single().Scheme);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("unauthorized", body.RootElement.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(
            body.RootElement.GetProperty("message").GetString()));

        var registration = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", TestClient.GetJwtCookie(registration));
        var wrongRole = await client.GetAsync("/api/admin/summary");
        Assert.Equal(HttpStatusCode.Unauthorized, wrongRole.StatusCode);
        using var wrongRoleBody = JsonDocument.Parse(await wrongRole.Content.ReadAsStringAsync());
        Assert.Equal("unauthorized", wrongRoleBody.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task HttpRequestRedirectsToHttps()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("http://localhost")
        });
        var response = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.Equal("https", response.Headers.Location?.Scheme);
    }

    [Fact]
    public async Task OpenApiDocumentsEachImplementedApiOperation()
    {
        using var factory = new TodoWebApplicationFactory("Development");
        using var client = TestClient.Create(factory);
        var response = await client.GetAsync("/swagger/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/tasks").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/tasks").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/tasks/{id}").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/tasks/{id}").TryGetProperty("put", out _));
        Assert.True(paths.GetProperty("/api/tasks/{id}").TryGetProperty("delete", out _));
        Assert.True(paths.GetProperty("/api/tasks/{id}/status").TryGetProperty("patch", out _));
        Assert.True(paths.GetProperty("/api/admin/summary").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/tasks").GetProperty("get")
            .GetProperty("responses").TryGetProperty("401", out _));
        Assert.True(paths.GetProperty("/api/admin/summary").GetProperty("get")
            .GetProperty("responses").TryGetProperty("401", out _));
    }

    [Fact]
    public async Task StructuredLogsExcludePasswordAndTaskNotes()
    {
        using var logs = new RecordingLoggerProvider();
        using var factory = new TodoWebApplicationFactory(loggerProvider: logs);
        using var client = TestClient.Create(factory);
        var registration = await TestClient.RegisterAsync(client, "member@example.test",
            "SecretPassword123!");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", TestClient.GetJwtCookie(registration));
        await client.PostAsJsonAsync("/api/tasks", new
        {
            title = "task",
            notes = "Private task note 123"
        });
        Assert.Contains(logs.Messages, message =>
            message.Contains("Task created", StringComparison.Ordinal));
        var entries = string.Join('\n', logs.Messages);
        Assert.DoesNotContain("SecretPassword123!", entries);
        Assert.DoesNotContain("Private task note 123", entries);
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        public ConcurrentBag<string> Messages { get; } = [];
        public ILogger CreateLogger(string categoryName) => new RecordingLogger(Messages);
        public void Dispose() { }

        private sealed class RecordingLogger(ConcurrentBag<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
                Exception? exception, Func<TState, Exception?, string> formatter)
            {
                messages.Add(formatter(state, exception));
            }
        }
    }
}
