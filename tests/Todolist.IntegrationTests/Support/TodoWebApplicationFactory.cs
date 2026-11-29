using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.IntegrationTests.Support;

public sealed class TodoWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _environmentName;
    private readonly ILoggerProvider? _loggerProvider;
    private readonly bool _quiet;
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(), $"todolist-test-{Guid.NewGuid():N}.db");

    private readonly string _signingKey = Convert.ToBase64String(
        RandomNumberGenerator.GetBytes(32));

    public string SigningKey => _signingKey;
    public string DatabasePath => _databasePath;
    public TestClock Clock { get; } = new(DateTimeOffset.UtcNow);

    public TodoWebApplicationFactory(string environmentName = "Testing",
        ILoggerProvider? loggerProvider = null, bool quiet = false)
    {
        _environmentName = environmentName;
        _loggerProvider = loggerProvider;
        _quiet = quiet;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseContentRoot(Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "../../../../../src/Todolist.Web")));
        builder.UseEnvironment(_environmentName);
        if (_quiet)
        {
            builder.ConfigureLogging(logging => logging.ClearProviders());
        }
        else if (_loggerProvider is not null)
        {
            builder.ConfigureLogging(logging => logging.AddProvider(_loggerProvider));
        }
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:TodoDb"] = $"Data Source={_databasePath}",
                ["Jwt:Issuer"] = "Todolist.Tests",
                ["Jwt:Audience"] = "Todolist.Tests",
                ["Jwt:SigningKey"] = _signingKey,
                ["HttpsRedirection:HttpsPort"] = "443",
                ["APPLICATIONINSIGHTS_CONNECTION_STRING"] =
                    "InstrumentationKey=00000000-0000-0000-0000-000000000001"
            });
        });
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(Clock);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            SqliteConnection.ClearAllPools();
            foreach (var path in new[] { _databasePath, _databasePath + "-shm", _databasePath + "-wal" })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}

public sealed class TestClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = utcNow;
}
