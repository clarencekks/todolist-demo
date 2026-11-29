namespace Todolist.Web.Domain;

public enum UserRole
{
    Member,
    Admin
}

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Email { get; set; }
    public required string NormalizedEmail { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Member;
    public DateTime CreatedAtUtc { get; set; }
    public List<TodoItem> TodoItems { get; set; } = [];
}
