using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;

namespace Todolist.Web.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).IsRequired().HasMaxLength(320);
            entity.Property(user => user.NormalizedEmail).IsRequired().HasMaxLength(320);
            entity.HasIndex(user => user.NormalizedEmail).IsUnique();
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.Property(user => user.CreatedAtUtc).IsRequired();
        });

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.ToTable("TodoItems");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Title).IsRequired().HasMaxLength(200);
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.Property(item => item.CreatedAtUtc).IsRequired();
            entity.Property(item => item.UpdatedAtUtc).IsRequired();
            entity.HasOne(item => item.Owner).WithMany(user => user.TodoItems)
                .HasForeignKey(item => item.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OwnerUserId, item.CreatedAtUtc });
            entity.HasIndex(item => new { item.OwnerUserId, item.Status, item.CreatedAtUtc });
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.ToTable("AuditEvents");
            entity.HasKey(audit => audit.Id);
            entity.Property(audit => audit.Action).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(audit => audit.OldStatus).HasConversion<string>().HasMaxLength(16);
            entity.Property(audit => audit.NewStatus).HasConversion<string>().HasMaxLength(16);
            entity.Property(audit => audit.OccurredAtUtc).IsRequired();
            entity.HasOne(audit => audit.Actor).WithMany()
                .HasForeignKey(audit => audit.ActorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(audit => audit.TargetTodoId);
            entity.HasIndex(audit => audit.OccurredAtUtc);
        });
    }
}
