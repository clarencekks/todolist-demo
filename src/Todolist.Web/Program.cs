using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Todolist.Web.Api;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;
using Todolist.Web.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Tasks", "MemberOnly");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AuthorizePage("/Account/Logout");
});
builder.Services.AddAntiforgery();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(
            Path.Combine(builder.Environment.ContentRootPath, ".data-protection-keys")));
}
builder.Services.Configure<HttpsRedirectionOptions>(
    builder.Configuration.GetSection("HttpsRedirection"));
builder.Logging.ClearProviders();
if (builder.Environment.IsProduction())
{
    builder.Services.AddApplicationInsightsTelemetry();
    builder.Logging.AddApplicationInsights();
}
else
{
    builder.Logging.AddConsole();
}
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")
        ?? "Data Source=todolist.db"));
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(options => options.IsValid(), "JWT issuer, audience, 60-minute lifetime, and signing key are required.")
    .ValidateOnStart();
builder.Services.AddTodoAuthentication();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<TodoService>();
builder.Services.AddScoped<AdminSummaryService>();
builder.Services.AddTodoOpenApi();
var app = builder.Build();

if (app.Environment.IsProduction())
{
    app.UseHsts();
}
if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapTaskEndpoints();
app.MapAdminEndpoints();
app.MapOpenApi("/api/openapi/{documentName}.json").RequireAuthorization();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/swagger/{documentName}.json").AllowAnonymous();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/swagger/v1.json", "Todolist Demo API v1"));
}

if (args.Contains("--seed-admin", StringComparer.Ordinal))
{
    await using var scope = app.Services.CreateAsyncScope();
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await database.Database.MigrateAsync();
    Console.Out.Write("管理員電子郵件：");
    var email = Console.ReadLine() ?? string.Empty;
    if (!await AdminBootstrap.SeedAsync(database, email,
        AdminBootstrap.ReadHiddenPassword, Console.Out))
    {
        Environment.ExitCode = 1;
    }
}
else
{
    app.Run();
}

public partial class Program;
