using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public static class DemoUserSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var password = configuration["DemoUsers:Password"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "DemoUsers:Password is not configured."
            );
        }

        var accounts = new[]
        {
            new User
            {
                Login = "manager1",
                Name = "Менеджер платформы",
                Role = UserRoles.Manager
            },
            new User
            {
                Login = "executor1",
                Name = "Исполнитель Иванов",
                Role = UserRoles.Executor
            },
            new User
            {
                Login = "executor2",
                Name = "Исполнитель Петрова",
                Role = UserRoles.Executor
            },
            new User
            {
                Login = "customer1",
                Name = "ИП Смирнова",
                Role = UserRoles.Customer
            }
        };

        foreach (var account in accounts)
        {
            var existing = await db.Users
                .SingleOrDefaultAsync(u => u.Login == account.Login);

            if (existing == null)
            {
                account.PasswordHash =
                    hasher.HashPassword(account, password);

                db.Users.Add(account);
            }
            else if (string.IsNullOrWhiteSpace(existing.PasswordHash))
            {
                existing.PasswordHash =
                    hasher.HashPassword(existing, password);
            }
        }

        await db.SaveChangesAsync();
    }
}