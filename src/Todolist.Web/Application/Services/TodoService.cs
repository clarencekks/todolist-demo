using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.Web.Application.Services;

public sealed record TodoCreateResult(TodoItem? Item, string? Error)
{
    public bool Succeeded => Item is not null;
}

public sealed record TodoMutationResult(TodoItem? Item, string? Error, bool NotFound)
{
    public bool Succeeded => Item is not null;
}

public sealed class TodoService(
    AppDbContext database, IClock clock, ILogger<TodoService> logger)
{
    private static readonly SemaphoreSlim WriteGate = new(1, 1);

    public Task<TodoCreateResult> CreateAsync(Guid ownerUserId, string title,
        string? notes, DateOnly? dueDate, CancellationToken cancellationToken = default) =>
        SerializeWriteAsync(() => CreateCoreAsync(ownerUserId, title, notes, dueDate,
            cancellationToken), cancellationToken);

    private async Task<TodoCreateResult> CreateCoreAsync(Guid ownerUserId, string title,
        string? notes, DateOnly? dueDate, CancellationToken cancellationToken = default)
    {
        var normalizedTitle = title?.Trim() ?? string.Empty;
        if (normalizedTitle.Length is < 1 or > 200)
        {
            return new(null, "標題必須為 1 至 200 個字元。");
        }

        var now = clock.UtcNow.UtcDateTime;
        var item = new TodoItem
        {
            OwnerUserId = ownerUserId,
            Title = normalizedTitle,
            Notes = notes,
            DueDate = dueDate,
            Status = TodoStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        database.TodoItems.Add(item);
        await database.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Task created: {TaskId} by {UserId}", item.Id, ownerUserId);
        return new(item, null);
    }

    public async Task<IReadOnlyList<TodoItem>> ListAsync(Guid ownerUserId, TodoStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = database.TodoItems.AsNoTracking()
            .Where(item => item.OwnerUserId == ownerUserId);
        if (status is not null)
        {
            query = query.Where(item => item.Status == status);
        }

        return await query.OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id).ToListAsync(cancellationToken);
    }

    public Task<TodoItem?> GetAsync(Guid ownerUserId, Guid id,
        CancellationToken cancellationToken = default) =>
        database.TodoItems.AsNoTracking().SingleOrDefaultAsync(
            item => item.Id == id && item.OwnerUserId == ownerUserId, cancellationToken);

    public Task<TodoMutationResult> UpdateAsync(Guid ownerUserId, Guid id,
        string title, string? notes, DateOnly? dueDate,
        CancellationToken cancellationToken = default) =>
        SerializeWriteAsync(() => UpdateCoreAsync(ownerUserId, id, title, notes, dueDate,
            cancellationToken), cancellationToken);

    private async Task<TodoMutationResult> UpdateCoreAsync(Guid ownerUserId, Guid id,
        string title, string? notes, DateOnly? dueDate,
        CancellationToken cancellationToken = default)
    {
        var item = await database.TodoItems.SingleOrDefaultAsync(
            candidate => candidate.Id == id && candidate.OwnerUserId == ownerUserId,
            cancellationToken);
        if (item is null)
        {
            return new(null, null, true);
        }

        var normalizedTitle = title?.Trim() ?? string.Empty;
        if (normalizedTitle.Length is < 1 or > 200)
        {
            return new(null, "標題必須為 1 至 200 個字元。", false);
        }

        item.Title = normalizedTitle;
        item.Notes = notes;
        item.DueDate = dueDate;
        item.UpdatedAtUtc = clock.UtcNow.UtcDateTime;
        await database.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Task edited: {TaskId} by {UserId}", id, ownerUserId);
        return new(item, null, false);
    }

    public Task<TodoMutationResult> ChangeStatusAsync(Guid ownerUserId, Guid id,
        TodoStatus status, CancellationToken cancellationToken = default) =>
        SerializeWriteAsync(() => ChangeStatusCoreAsync(ownerUserId, id, status,
            cancellationToken), cancellationToken);

    private async Task<TodoMutationResult> ChangeStatusCoreAsync(Guid ownerUserId, Guid id,
        TodoStatus status, CancellationToken cancellationToken = default)
    {
        var item = await database.TodoItems.SingleOrDefaultAsync(
            candidate => candidate.Id == id && candidate.OwnerUserId == ownerUserId,
            cancellationToken);
        if (item is null)
        {
            return new(null, null, true);
        }

        if (item.Status == status)
        {
            return new(item, null, false);
        }

        var now = clock.UtcNow.UtcDateTime;
        var oldStatus = item.Status;
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        item.Status = status;
        item.UpdatedAtUtc = now;
        database.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = ownerUserId,
            TargetTodoId = id,
            Action = AuditAction.StatusChanged,
            OldStatus = oldStatus,
            NewStatus = status,
            OccurredAtUtc = now
        });
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Task status changed: {TaskId} by {UserId} from {OldStatus} to {NewStatus}",
            id, ownerUserId, oldStatus, status);
        return new(item, null, false);
    }

    public Task<bool> DeleteAsync(Guid ownerUserId, Guid id,
        CancellationToken cancellationToken = default) =>
        SerializeWriteAsync(() => DeleteCoreAsync(ownerUserId, id,
            cancellationToken), cancellationToken);

    private async Task<bool> DeleteCoreAsync(Guid ownerUserId, Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await database.TodoItems.SingleOrDefaultAsync(
            candidate => candidate.Id == id && candidate.OwnerUserId == ownerUserId,
            cancellationToken);
        if (item is null)
        {
            return false;
        }

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        database.TodoItems.Remove(item);
        database.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = ownerUserId,
            TargetTodoId = id,
            Action = AuditAction.Deleted,
            OccurredAtUtc = clock.UtcNow.UtcDateTime
        });
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Task deleted: {TaskId} by {UserId}", id, ownerUserId);
        return true;
    }

    private static async Task<T> SerializeWriteAsync<T>(Func<Task<T>> operation,
        CancellationToken cancellationToken)
    {
        await WriteGate.WaitAsync(cancellationToken);
        try
        {
            return await operation();
        }
        finally
        {
            WriteGate.Release();
        }
    }
}
