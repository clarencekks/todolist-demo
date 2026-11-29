using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;
using Todolist.Web.Infrastructure;

namespace Todolist.Web.Application.Services;

public sealed record RegistrationResult(User? User, string? Error)
{
    public bool Succeeded => User is not null;
}

public sealed class AccountService(
    AppDbContext database,
    IClock clock,
    ILogger<AccountService> logger)
{
    public async Task<RegistrationResult> RegisterAsync(
        string email, string password, CancellationToken cancellationToken = default)
    {
        email = email.Trim();
        if (!MailAddress.TryCreate(email, out var address)
            || !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
        {
            return new(null, "請輸入有效的電子郵件地址。");
        }

        if (password.Length < 8)
        {
            return new(null, "密碼至少需要 8 個字元。");
        }

        var normalized = email.ToLowerInvariant();
        if (await database.Users.AnyAsync(user => user.NormalizedEmail == normalized, cancellationToken))
        {
            return new(null, "此電子郵件已註冊。");
        }

        var user = new User
        {
            Email = email,
            NormalizedEmail = normalized,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12),
            Role = UserRole.Member,
            CreatedAtUtc = clock.UtcNow.UtcDateTime
        };

        database.Users.Add(user);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Member registered: {UserId}", user.Id);
            return new(user, null);
        }
        catch (DbUpdateException)
        {
            database.Entry(user).State = EntityState.Detached;
            return new(null, "此電子郵件已註冊。");
        }
    }

    public async Task<User?> AuthenticateAsync(
        string email, string password, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var user = await database.Users.SingleOrDefaultAsync(
            candidate => candidate.NormalizedEmail == normalized, cancellationToken);
        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            logger.LogWarning("Invalid sign-in attempt");
            return null;
        }

        logger.LogInformation("Member signed in: {UserId}", user.Id);
        return user;
    }
}
