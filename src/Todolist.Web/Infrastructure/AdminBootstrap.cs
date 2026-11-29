using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Todolist.Web.Domain;

namespace Todolist.Web.Infrastructure;

public static class AdminBootstrap
{
    public static async Task<bool> SeedAsync(AppDbContext database, string email,
        Func<string?> readHiddenPassword, TextWriter output,
        CancellationToken cancellationToken = default)
    {
        email = email.Trim();
        if (!MailAddress.TryCreate(email, out var address)
            || !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
        {
            output.WriteLine("請輸入有效的電子郵件地址。");
            return false;
        }

        var normalized = email.ToLowerInvariant();
        if (await database.Users.AnyAsync(user => user.NormalizedEmail == normalized,
            cancellationToken))
        {
            output.WriteLine("此帳號已存在。");
            return false;
        }

        output.Write("密碼：");
        var password = readHiddenPassword() ?? string.Empty;
        output.WriteLine();
        if (password.Length < 8)
        {
            output.WriteLine("密碼至少需要 8 個字元。");
            return false;
        }

        database.Users.Add(new User
        {
            Email = email,
            NormalizedEmail = normalized,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12),
            Role = UserRole.Admin,
            CreatedAtUtc = DateTime.UtcNow
        });
        await database.SaveChangesAsync(cancellationToken);
        output.WriteLine("管理員已建立。");
        return true;
    }

    public static string ReadHiddenPassword()
    {
        var password = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }
    }
}
