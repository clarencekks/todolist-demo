using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.Tokens;

namespace Todolist.IntegrationTests.Support;

public static class TestClient
{
    public static HttpClient Create(TodoWebApplicationFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = true
        });

    public static async Task<HttpResponseMessage> PostFormAsync(
        HttpClient client, string path, Dictionary<string, string> fields)
    {
        var page = await client.GetAsync(path.Split('?')[0]);
        var html = await page.Content.ReadAsStringAsync();
        var token = Regex.Match(html,
            "<input[^>]*name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase).Groups[1].Value;
        if (string.IsNullOrEmpty(token))
        {
            throw new InvalidOperationException($"Antiforgery token not found at {path}: {page.StatusCode}");
        }

        fields["__RequestVerificationToken"] = token;
        return await client.PostAsync(path, new FormUrlEncodedContent(fields));
    }

    public static Task<HttpResponseMessage> RegisterAsync(
        HttpClient client, string email, string password = "TestPassword123!") =>
        PostFormAsync(client, "/Account/Register", new Dictionary<string, string>
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password
        });

    public static Task<HttpResponseMessage> LoginAsync(
        HttpClient client, string email, string password = "TestPassword123!") =>
        PostFormAsync(client, "/Account/Login", new Dictionary<string, string>
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password
        });

    public static string GetJwtCookie(HttpResponseMessage response)
    {
        var cookie = response.Headers.GetValues("Set-Cookie")
            .First(value => value.StartsWith("TodoAuth=", StringComparison.Ordinal));
        return Uri.UnescapeDataString(cookie.Split(';')[0]["TodoAuth=".Length..]);
    }

    public static string CreateToken(TodoWebApplicationFactory factory, string role,
        DateTime? expiresUtc = null, string? subject = null)
    {
        var now = DateTime.UtcNow;
        var jwt = new JwtSecurityToken(
            issuer: "Todolist.Tests",
            audience: "Todolist.Tests",
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, subject ?? Guid.NewGuid().ToString()),
                new Claim("role", role)
            ],
            notBefore: now.AddMinutes(-65),
            expires: expiresUtc ?? now.AddMinutes(55),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Convert.FromBase64String(factory.SigningKey)),
                SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
