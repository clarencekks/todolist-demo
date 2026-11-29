using Todolist.Web.Application.Services;

namespace Todolist.Web.Api;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/admin/summary", async (
            AdminSummaryService summary, CancellationToken cancellationToken) =>
            Results.Ok(await summary.GetAsync(cancellationToken)))
            .RequireAuthorization("AdminOnly")
            .WithTags("Admin")
            .WithName("GetAdminSummary");
        return app;
    }
}
