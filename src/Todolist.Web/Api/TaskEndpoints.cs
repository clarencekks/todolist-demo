using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Todolist.Web.Application.Services;
using Todolist.Web.Domain;

namespace Todolist.Web.Api;

public sealed record TaskInput(string? Title, string? Notes, DateOnly? DueDate);
public sealed record TaskStatusInput(string? Status);
public sealed record ApiError(string Code, string Message);
public sealed record TaskResponse(
    Guid Id, string Title, string? Notes, DateOnly? DueDate, string Status,
    DateTime CreatedAtUtc, DateTime UpdatedAtUtc)
{
    public static TaskResponse From(TodoItem item) => new(
        item.Id, item.Title, item.Notes, item.DueDate,
        item.Status == TodoStatus.Pending ? "pending" : "completed",
        item.CreatedAtUtc, item.UpdatedAtUtc);
}

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks")
            .RequireAuthorization("MemberOnly")
            .WithTags("Tasks");

        group.MapGet("", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, string? status,
            CancellationToken cancellationToken) =>
        {
            TodoStatus? filter = status?.ToLowerInvariant() switch
            {
                null or "pending" => TodoStatus.Pending,
                "completed" => TodoStatus.Completed,
                "all" => null,
                _ => (TodoStatus)(-1)
            };
            if (filter == (TodoStatus)(-1))
            {
                return Results.BadRequest(new ApiError("invalid_status", "無效的狀態篩選。"));
            }

            var items = await tasks.ListAsync(UserId(principal), filter, cancellationToken);
            return Results.Ok(items.Select(TaskResponse.From));
        }).WithName("ListTasks");

        group.MapPost("", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, TaskInput input,
            CancellationToken cancellationToken) =>
        {
            var result = await tasks.CreateAsync(UserId(principal),
                input.Title ?? string.Empty, input.Notes, input.DueDate, cancellationToken);
            return result.Succeeded
                ? Results.Created($"/api/tasks/{result.Item!.Id}", TaskResponse.From(result.Item))
                : Results.BadRequest(new ApiError("invalid_task", result.Error!));
        }).WithName("CreateTask");

        group.MapGet("/{id:guid}", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, Guid id,
            CancellationToken cancellationToken) =>
        {
            var item = await tasks.GetAsync(UserId(principal), id, cancellationToken);
            return item is null
                ? Results.NotFound(new ApiError("not_found", "找不到此事項。"))
                : Results.Ok(TaskResponse.From(item));
        }).WithName("GetTask");

        group.MapPut("/{id:guid}", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, Guid id, TaskInput input,
            CancellationToken cancellationToken) =>
        {
            var result = await tasks.UpdateAsync(UserId(principal), id,
                input.Title ?? string.Empty, input.Notes, input.DueDate, cancellationToken);
            return result.NotFound
                ? Results.NotFound(new ApiError("not_found", "找不到此事項。"))
                : result.Succeeded
                    ? Results.Ok(TaskResponse.From(result.Item!))
                    : Results.BadRequest(new ApiError("invalid_task", result.Error!));
        }).WithName("UpdateTask");

        group.MapPatch("/{id:guid}/status", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, Guid id, TaskStatusInput input,
            CancellationToken cancellationToken) =>
        {
            var status = input.Status?.ToLowerInvariant() switch
            {
                "pending" => TodoStatus.Pending,
                "completed" => TodoStatus.Completed,
                _ => (TodoStatus)(-1)
            };
            if (status == (TodoStatus)(-1))
            {
                return Results.BadRequest(new ApiError("invalid_status", "無效的狀態。"));
            }

            var result = await tasks.ChangeStatusAsync(UserId(principal), id,
                status, cancellationToken);
            return result.NotFound
                ? Results.NotFound(new ApiError("not_found", "找不到此事項。"))
                : Results.Ok(TaskResponse.From(result.Item!));
        }).WithName("ChangeTaskStatus");

        group.MapDelete("/{id:guid}", async Task<IResult> (
            ClaimsPrincipal principal, TodoService tasks, Guid id,
            CancellationToken cancellationToken) =>
        {
            var deleted = await tasks.DeleteAsync(UserId(principal), id, cancellationToken);
            return deleted
                ? Results.NoContent()
                : Results.NotFound(new ApiError("not_found", "找不到此事項。"));
        }).WithName("DeleteTask");

        return app;
    }

    private static Guid UserId(ClaimsPrincipal principal) =>
        Guid.Parse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}
