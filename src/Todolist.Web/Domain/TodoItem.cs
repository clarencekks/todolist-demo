namespace Todolist.Web.Domain;

public enum TodoStatus
{
    Pending,
    Completed
}

public sealed class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerUserId { get; set; }
    public User Owner { get; set; } = null!;
    public required string Title { get; set; }
    public string? Notes { get; set; }
    public DateOnly? DueDate { get; set; }
    public TodoStatus Status { get; set; } = TodoStatus.Pending;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
