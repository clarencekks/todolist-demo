namespace Todolist.Web.Domain;

public enum AuditAction
{
    StatusChanged,
    Deleted
}

public sealed class AuditEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ActorUserId { get; set; }
    public User Actor { get; set; } = null!;
    public Guid TargetTodoId { get; set; }
    public AuditAction Action { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public TodoStatus? OldStatus { get; set; }
    public TodoStatus? NewStatus { get; set; }
}
