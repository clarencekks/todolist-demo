using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todolist.IntegrationTests.Support;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

var duration = TimeSpan.FromMinutes(args.Length > 0 ? double.Parse(args[0]) : 10);
var warmup = TimeSpan.FromSeconds(args.Length > 1 ? double.Parse(args[1]) : 30);
using var factory = new TodoWebApplicationFactory(quiet: true);
var userIds = new List<Guid>();
var taskIds = new Dictionary<Guid, Guid>();
var adminId = Guid.Empty;
await using (var scope = factory.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (var account = 0; account < 100; account++)
    {
        var user = new User
        {
            Email = $"load{account}@example.test",
            NormalizedEmail = $"load{account}@example.test",
            PasswordHash = "seeded-benchmark-only",
            Role = UserRole.Member,
            CreatedAtUtc = DateTime.UtcNow
        };
        database.Users.Add(user);
        userIds.Add(user.Id);
        for (var task = 0; task < 500; task++)
        {
            var item = new TodoItem
            {
                OwnerUserId = user.Id,
                Title = $"Load task {account}-{task}",
                Status = TodoStatus.Pending,
                CreatedAtUtc = DateTime.UtcNow.AddMinutes(-task),
                UpdatedAtUtc = DateTime.UtcNow.AddMinutes(-task)
            };
            database.TodoItems.Add(item);
            if (task == 0) taskIds[user.Id] = item.Id;
        }

        await database.SaveChangesAsync();
        database.ChangeTracker.Clear();
    }
    var admin = new User
    {
        Email = "load-admin@example.test",
        NormalizedEmail = "load-admin@example.test",
        PasswordHash = "seeded-benchmark-only",
        Role = UserRole.Admin,
        CreatedAtUtc = DateTime.UtcNow
    };
    database.Users.Add(admin);
    await database.SaveChangesAsync();
    adminId = admin.Id;
}

var samples = new ConcurrentDictionary<string, ConcurrentBag<double>>();
var errors = new ConcurrentBag<string>();
var temporaryIds = new Guid?[20];
using var adminClient = TestClient.Create(factory);
adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Bearer", TestClient.CreateToken(factory, "Admin", subject: adminId.ToString()));
var start = Stopwatch.StartNew();
var measureAt = warmup;
var endAt = warmup + duration;
await Task.WhenAll(Enumerable.Range(0, 20).Select(async worker =>
{
    var userId = userIds[worker];
    using var client = TestClient.Create(factory);
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        "Bearer", TestClient.CreateToken(factory, "Member", subject: userId.ToString()));
    client.DefaultRequestHeaders.Add("Cookie",
        $"TodoAuth={client.DefaultRequestHeaders.Authorization.Parameter}");
    var iteration = 0;
    var completed = false;
    while (start.Elapsed < endAt)
    {
        await Task.Delay(250 + (worker * 37 + iteration * 53) % 250);
        var choice = iteration++ % 9;
        var key = choice switch
        {
            0 => "list",
            1 => "get",
            2 => "update",
            3 => "status",
            4 => "create",
            5 => "delete",
            6 => "page",
            8 => "admin",
            _ => "list"
        };
        var watch = Stopwatch.StartNew();
        try
        {
            using var response = choice switch
            {
                0 or 7 => await client.GetAsync("/api/tasks?status=pending"),
                1 => await client.GetAsync($"/api/tasks/{taskIds[userId]}"),
                2 => await client.PutAsJsonAsync($"/api/tasks/{taskIds[userId]}",
                    new { title = "Load task updated" }),
                3 => await client.PatchAsJsonAsync($"/api/tasks/{taskIds[userId]}/status",
                    new { status = completed ? "pending" : "completed" }),
                4 => await client.PostAsJsonAsync("/api/tasks", new { title = "Temporary load task" }),
                5 => await DeleteTemporaryAsync(client),
                8 => await adminClient.GetAsync("/api/admin/summary"),
                _ => await client.GetAsync("/Tasks")
            };
            if (!response.IsSuccessStatusCode)
            {
                errors.Add($"{key}:{(int)response.StatusCode}");
            }
            else if (choice == 4)
            {
                var created = await response.Content.ReadFromJsonAsync<CreatedTask>();
                temporaryIds[worker] = created?.Id;
            }
            else if (choice == 5)
            {
                temporaryIds[worker] = null;
            }
            else if (choice == 3)
            {
                completed = !completed;
            }
        }
        catch (Exception exception)
        {
            errors.Add($"{key}:{exception.GetType().Name}");
        }
        finally
        {
            watch.Stop();
            if (start.Elapsed >= measureAt)
            {
                samples.GetOrAdd(key, _ => []).Add(watch.Elapsed.TotalMilliseconds);
            }
        }
    }

    async Task<HttpResponseMessage> DeleteTemporaryAsync(HttpClient http)
    {
        var id = temporaryIds[worker];
        return id is null
            ? await http.GetAsync($"/api/tasks/{taskIds[userId]}")
            : await http.DeleteAsync($"/api/tasks/{id}");
    }
}));

var metrics = samples.OrderBy(pair => pair.Key).ToDictionary(pair => pair.Key, pair =>
{
    var values = pair.Value.OrderBy(value => value).ToArray();
    return new
    {
        Count = values.Length,
        MaxMs = Math.Round(values[^1], 2),
        P95Ms = Math.Round(values[(int)Math.Floor((values.Length - 1) * .95)], 2)
    };
});
Console.Out.WriteLine(System.Text.Json.JsonSerializer.Serialize(new
{
    DurationSeconds = duration.TotalSeconds,
    WarmupSeconds = warmup.TotalSeconds,
    Accounts = 100,
    TasksPerAccount = 500,
    ConcurrentUsers = 20,
    Metrics = metrics,
    ErrorCount = errors.Count,
    SampleErrors = errors.Take(10).ToArray()
}));
if (errors.Count > 0 || metrics.Any(pair => pair.Key != "page" && pair.Value.MaxMs > 500)
    || metrics.GetValueOrDefault("page")?.P95Ms > 2000)
{
    Environment.ExitCode = 1;
}

record CreatedTask(Guid Id);
