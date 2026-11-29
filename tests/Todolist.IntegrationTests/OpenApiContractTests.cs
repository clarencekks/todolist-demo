using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Todolist.IntegrationTests.Support;

namespace Todolist.IntegrationTests;

public sealed class OpenApiContractTests
{
    [Fact]
    public async Task ProtectedDocumentDescribesTaskRoutesAndBearerSecurity()
    {
        using var factory = new TodoWebApplicationFactory();
        using var client = TestClient.Create(factory);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/openapi/v1.json")).StatusCode);

        var registration = await TestClient.RegisterAsync(client, "member@example.test");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestClient.GetJwtCookie(registration));
        var response = await client.GetAsync("/api/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/tasks", out var tasks));
        Assert.True(tasks.TryGetProperty("get", out _));
        Assert.True(tasks.TryGetProperty("post", out _));
        Assert.True(paths.TryGetProperty("/api/tasks/{id}", out _));
        Assert.True(document.RootElement.GetProperty("components")
            .GetProperty("securitySchemes").TryGetProperty("Bearer", out _));
    }
}
